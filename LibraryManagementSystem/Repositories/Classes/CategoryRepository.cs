using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Classes
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly LibraryDbContext _dbContext;

        public CategoryRepository(LibraryDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Include(c => c.Books)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public override async Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.SubCategories)
                .Include(c => c.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }
    }
}
