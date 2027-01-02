using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.DTOs.Category;
using LibraryManagementSystem.Services.Classes;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(CancellationToken ct)
        {
            var cat = await _categoryService.GetAllAsync(ct);
            return Ok(cat);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
        {
            var cat = await _categoryService.GetByIdAsync(id, ct);
            return cat is null ? NotFound() : Ok(cat);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto categoryDto, CancellationToken ct)
        {
            var cat = await _categoryService.CreateAsync(categoryDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = cat.Id }, cat);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var res = await _categoryService.DeleteAsync(id, ct);
            return res ? NoContent() : NotFound();
        }
    }
}
