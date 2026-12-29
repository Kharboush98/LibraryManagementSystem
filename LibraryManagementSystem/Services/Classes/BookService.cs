using AutoMapper;
using LibraryManagementSystem.DTOs.Book;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services.Interfaces;

namespace LibraryManagementSystem.Services.Classes
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IGenericRepository<Authors> _authorRepo;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepo, ICategoryRepository categoryRepo,
                           IGenericRepository<Authors> authorRepo, IMapper mapper)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _authorRepo = authorRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync(CancellationToken ct = default)
        {
            var book = await _bookRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<BookDto>>(book);
        }

        public async Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var book = await _bookRepo.GetByIdWithDetailsAsync(id, ct: ct);
            if (book is null)
                return null;

            return _mapper.Map<BookDto>(book);
        }

        public async Task<BookDto> CreateAsync(CreateBookDto bookDto, CancellationToken ct = default)
        {
            if (await _bookRepo.AnyAsync(b => b.ISBN == bookDto.ISBN, ct))
                throw new ConflictException($"Book with ISBN '{bookDto.ISBN}' already exists.");

            var authors = await _authorRepo.GetByIdsAsync(bookDto.AuthorIds, ct);
            if (authors.Count() != bookDto.AuthorIds.Distinct().Count())
                throw new NotFoundException("One or more specified Author IDs were not found.");

            var categories = await _categoryRepo.GetByIdsAsync(bookDto.CategoryIds, ct);
            if (categories.Count() != bookDto.CategoryIds.Distinct().Count())
                throw new NotFoundException("One or more specified Category IDs were not found.");

            var book = _mapper.Map<Book>(bookDto);

            book.AvailableCopies = bookDto.TotalCopies;
            book.Authors = authors.ToList();
            book.Categories = categories.ToList();

            // For testing Only
             book.AdminId = 1;

            await _bookRepo.AddAsync(book, ct);
            return _mapper.Map<BookDto>(book);
        }


        public async Task<bool> UpdateAsync(int id, UpdateBookDto bookDto, CancellationToken ct = default)
        {
            var book = await _bookRepo.GetByIdWithDetailsAsync(id, false, ct);
            if (book is null)
                return false;

            // For testing Only
            book.AdminId = 1;

            if (await _bookRepo.AnyAsync(b => b.ISBN == bookDto.ISBN && b.Id != id, ct))
                throw new ConflictException($"Book with ISBN '{bookDto.ISBN}' already exists.");

            int copyDifference = bookDto.TotalCopies - book.TotalCopies;
            int newAvailableCopies = book.AvailableCopies + copyDifference;
            if (newAvailableCopies < 0)
                throw new BadRequestException("Total copies cannot be less than currently borrowed copies.");

            var authors = await _authorRepo.GetByIdsAsync(bookDto.AuthorIds, ct);
            if (authors.Count() != bookDto.AuthorIds.Distinct().Count())
                throw new NotFoundException("One or more specified Author IDs were not found.");

            var categories = await _categoryRepo.GetByIdsAsync(bookDto.CategoryIds, ct);
            if (categories.Count() != bookDto.CategoryIds.Distinct().Count())
                throw new NotFoundException("One or more specified Category IDs were not found.");

            _mapper.Map(bookDto, book);
            book.AvailableCopies = newAvailableCopies;

            book.Authors.Clear();
            foreach (var author in authors)
                book.Authors.Add(author);

            book.Categories.Clear();
            foreach (var category in categories)
                book.Categories.Add(category);

            var res = await _bookRepo.UpdateAsync(book, ct);
            return res > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var book = await _bookRepo.GetByIdAsync(id, ct);
            if(book is  null)
                return false;

            var res = await _bookRepo.DeleteAsync(book, ct);
            return res > 0;
        }

        public async Task<IEnumerable<BookDto>> SearchAsync(int? categoryId = null, int? authorId = null, string? title = null, CancellationToken ct = default)
        {
            var books = await _bookRepo.FilterBooksAsync(categoryId, authorId, title, ct);
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
    }
}
