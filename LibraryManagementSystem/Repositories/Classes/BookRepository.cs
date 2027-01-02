using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Classes
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        private readonly LibraryDbContext _dbContext;

        public BookRepository(LibraryDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Books.Include(b => b.Authors)
                                         .Include(b => b.Categories)
                                         .AsNoTracking()
                                         .ToListAsync(ct);
        }

        public override async Task<Book?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Books.Include(b => b.Authors)
                                         .Include(b => b.Categories)
                                         .AsNoTracking()
                                         .FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        public async Task<Book?> GetByIdWithDetailsAsync(int id, bool asNoTracking = true, CancellationToken ct = default)
        {
            IQueryable<Book> query = _dbContext.Books.Include(b => b.Authors)
                                                     .Include(b => b.Categories);

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        public async Task<IEnumerable<Book>> FilterBooksAsync(int? categoryId, int? authorId, string? title, CancellationToken ct = default)
        {
            var query = _dbContext.Books.Include(b => b.Authors)
                                         .Include(b => b.Categories)
                                         .AsNoTracking()
                                         .AsQueryable();

            if(categoryId.HasValue)
                query = query.Where(b => b.Categories.Any(c => c.Id == categoryId));

            if(authorId.HasValue)
                query = query.Where(b => b.Authors.Any(a => a.Id == authorId));

            if(!string.IsNullOrWhiteSpace(title))
            {
                var searchTitle = title.Trim().ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(searchTitle));
            }

            return await query.ToListAsync(ct);
        }
    }
}
