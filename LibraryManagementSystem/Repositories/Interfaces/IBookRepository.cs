using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories.Interfaces
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<IEnumerable<Book>> FilterBooksAsync(int? categoryId, int? authorId, string? title, CancellationToken ct = default);
        public Task<Book?> GetByIdWithDetailsAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    }
}
