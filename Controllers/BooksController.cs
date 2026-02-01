using Microsoft.AspNetCore.Mvc;
using hw2_c_.Models;
namespace hw2_c_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> _books = new()
        {
            new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book { Id = 2, Title = "Dune", Author = "Frank Herbert", Year = 1965 },
            new Book { Id = 3, Title = "It", Author = "Stephen King", Year = 1986 }
        };

        // GET /api/books
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_books);
        }

        // GET /api/books/{id}
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found");

            return Ok(book);
        }

        // GET /api/books/search?title=...&author=...
        [HttpGet("search")]
        public IActionResult Search(
            [FromQuery] string title,
            [FromQuery] string? author)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Title is required");

            var query = _books
                .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b =>
                    b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(query.ToList());
        }

        // POST /api/books
        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                book.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            book.Id = _books.Max(b => b.Id) + 1;
            _books.Add(book);

            return CreatedAtAction(
                nameof(GetById),
                new { id = book.Id },
                book
            );
        }

        // PUT /api/books/{id}
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Book updatedBook)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found");

            if (string.IsNullOrWhiteSpace(updatedBook.Title) ||
                string.IsNullOrWhiteSpace(updatedBook.Author) ||
                updatedBook.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;

            return Ok(book);
        }

        // DELETE /api/books/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Book not found");

            _books.Remove(book);
            return NoContent();
        }
    }
}
