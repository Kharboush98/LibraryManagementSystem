using AutoMapper;
using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services.Interfaces;

namespace LibraryManagementSystem.Services.Classes
{
    public class AuthorService : IAuthorService
    {
        private readonly IGenericRepository<Authors> _authorRepo;
        private readonly IMapper _mapper;

        public AuthorService(IGenericRepository<Authors> authorRepo, IMapper mapper)
        {
            _authorRepo = authorRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var authors = await _authorRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }

        public async Task<AuthorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var author = await _authorRepo.GetByIdAsync(id, ct);
            if(author is null)
                return null;

            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<AuthorDto> CreateAsync(CreateAuthorDto authorDto, CancellationToken ct = default)
        {
            if (await _authorRepo.AnyAsync(a => a.Name == authorDto.Name, ct))
                throw new ConflictException($"Author with name '{authorDto.Name}' already exists ");

            var author = _mapper.Map<Authors>(authorDto);
            
            // For testing Only
            author.AdminId = 1;

            await _authorRepo.AddAsync(author, ct);
            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var author = await _authorRepo.GetByIdAsync(id, ct);
            if (author is null)
                return false;

            // For testing Only
            author.AdminId = 1;

            var res = await _authorRepo.DeleteAsync(author, ct);
            return res > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdateAuthorDto authorDto, CancellationToken ct = default)
        {
            var author = await _authorRepo.GetByIdAsync(id, ct);
            if (author is null)
                return false;

            // For testing Only
            author.AdminId = 1;

            if (await _authorRepo.AnyAsync(C => C.Name == authorDto.Name && C.Id != id, ct))
                throw new ConflictException($"Author with name '{authorDto.Name}' already exists ");

            _mapper.Map(authorDto, author);
            var res = await _authorRepo.UpdateAsync(author, ct);
            return res > 0;
        }
    }
}
