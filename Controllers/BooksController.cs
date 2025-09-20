using firstRestfulApi.Data;
using firstRestfulApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace firstRestfulApi_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //static private List<Book> books = new List<Book>()
        //{
        //    new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Year = 1925 },
        //    new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Year = 1960 },
        //    new Book { Id = 3, Title = "1984", Author = "George Orwell", Year = 1949 },
        //    new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Year = 1813 },
        //    new Book { Id = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Year = 1951 }
        //};
        private readonly FirstApiContext _context;
        public BooksController(FirstApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        async public Task<ActionResult<List<Book>>> GetAllBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int Id, Book UpdatedBook)
        {
            var book = await _context.Books.FindAsync(Id);
            if (book == null)
                return NotFound();
            book.Id = UpdatedBook.Id;
            book.Title = UpdatedBook.Title;
            book.Author = UpdatedBook.Author;
            book.Year = UpdatedBook.Year;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int Id)
        {
            var book = await _context.Books.FindAsync(Id);
            if (book == null)
                return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
