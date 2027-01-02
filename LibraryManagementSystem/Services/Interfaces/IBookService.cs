using LibraryManagementSystem.DTOs.Book;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync(CancellationToken ct = default);
        Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<BookDto> CreateAsync(CreateBookDto bookDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateBookDto bookDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<BookDto>> SearchAsync( int? categoryId = null, int? authorId = null,
                                                string? title = null, CancellationToken ct = default);
    }
}
