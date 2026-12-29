using LibraryManagementSystem.DTOs.Author;
using LibraryManagementSystem.DTOs.Book;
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
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? categoryId,[FromQuery] int? authorId,
                                                                     [FromQuery] string? title, CancellationToken ct)
        {
            var books = (categoryId.HasValue || authorId.HasValue || !string.IsNullOrWhiteSpace(title))
                            ? await _bookService.SearchAsync(categoryId, authorId, title, ct)
                            : await _bookService.GetAllAsync(ct);

            return Ok(books);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken ct)
        {
            var book = await _bookService.GetByIdAsync(id, ct);
            return book is null ? NotFound() : Ok(book);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookDto>> Create(CreateBookDto bookDto, CancellationToken ct)
        {
            var book = await _bookService.CreateAsync(bookDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> Update(int id, UpdateBookDto bookDto, CancellationToken ct)
        {
            var res = await _bookService.UpdateAsync(id, bookDto, ct);
            return res ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var res = await _bookService.DeleteAsync(id, ct);
            return res ? NoContent() : NotFound();
        }
    }
}
