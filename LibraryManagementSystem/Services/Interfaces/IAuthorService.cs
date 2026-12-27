using LibraryManagementSystem.DTOs.Author;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync(CancellationToken ct = default);
        Task<AuthorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AuthorDto> CreateAsync(CreateAuthorDto authorDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateAuthorDto authorDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
