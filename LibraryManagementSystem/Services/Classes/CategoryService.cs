using AutoMapper;
using ClinicManagement.Exceptions;
using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.DTOs.Category;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services.Interfaces;

namespace LibraryManagementSystem.Services.Classes
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto categoryDto, CancellationToken ct = default)
        {
            if (await _categoryRepo.AnyAsync(c => c.Name == categoryDto.Name, ct))
                throw new ConflictException($"Category with name '{categoryDto.Name}' already exists.");

            if (categoryDto.ParentCategoryId.HasValue && !await _categoryRepo.AnyAsync(c => c.Id == categoryDto.ParentCategoryId.Value, ct))
            {
                throw new BadRequestException($"Parent category with ID '{categoryDto.ParentCategoryId.Value}' was not found.");
            }

            var category = _mapper.Map<Category>(categoryDto);
            
            // For testing Only
             category.AdminId = 1;

            await _categoryRepo.AddAsync(category, ct);
            var createdCategory = await _categoryRepo.GetByIdAsync(category.Id, ct);
            return _mapper.Map<CategoryDto>(createdCategory ?? category);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var cat = await _categoryRepo.GetByIdAsync(id, ct);
            if(cat is null)
                return false;

            // For testing Only
            cat.AdminId = 1;

            var res = await _categoryRepo.DeleteAsync(cat, ct);
            return res > 0;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken ct = default)
        {
            var category = await _categoryRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<CategoryDto>>(category);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var category = await _categoryRepo.GetByIdAsync(id, ct);
            if (category is null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }
    }
}
