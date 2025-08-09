using KitapProjesi.API.Data;
using KitapProjesi.API.DTOs;
using KitapProjesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitapProjesi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        
        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<BookSummaryDto>>> GetBooks()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Photo)
                .Select(b => new BookSummaryDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Description = b.Description,
                    Price = b.Price,

                    HasPhoto = b.Photo != null,
                    StockQuantity = b.StockQuantity,
                    CategoryId = b.CategoryId,
                    CategoryName = b.Category != null ? b.Category.Name : "-"
                }).ToListAsync();
            return Ok(books);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDetailDto>> GetBookById(int id)
        {
            
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Photo)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var bookDetailDto = new BookDetailDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                Price = book.Price,

                HasPhoto = book.Photo != null,
                StockQuantity = book.StockQuantity,
                CategoryId = book.CategoryId,
                CategoryName = book.Category?.Name ?? "-"
            };

            return Ok(bookDetailDto);
        }

        
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(CreateBookDto createBookDto)
        {
            var newBook = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Description = createBookDto.Description,
                Price = createBookDto.Price,

                StockQuantity = createBookDto.StockQuantity,
                CategoryId = createBookDto.CategoryId
            };
            Console.WriteLine(newBook);
            await _context.Books.AddAsync(newBook);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateBookDto)
        {
            var bookToUpdate = await _context.Books.FindAsync(id);

            if (bookToUpdate == null)
            {
                return NotFound();
            }

            bookToUpdate.Title = updateBookDto.Title;
            bookToUpdate.Author = updateBookDto.Author;
            bookToUpdate.Description = updateBookDto.Description;
            bookToUpdate.Price = updateBookDto.Price;

            bookToUpdate.StockQuantity = updateBookDto.StockQuantity;
            bookToUpdate.CategoryId = updateBookDto.CategoryId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var bookToDelete = await _context.Books.FindAsync(id);

            if (bookToDelete == null)
            {
                return NotFound();
            }

            _context.Books.Remove(bookToDelete);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}