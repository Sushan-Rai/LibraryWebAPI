using LibraryManagement.Models;
using LibraryManagement.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = _bookService.GetBooks();
            return Ok(books);
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _bookService.GetBookItemById(id);

            if (book == null)
            {
                return NotFound(new
                {
                    message = $"Book with Id {id} not found"
                });
            }

            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                return BadRequest(new
                {
                    message = "Book title should not be empty"
                });
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                return BadRequest(new
                {
                    message = "Author name should not be empty"
                });
            }

            if (book.AvailableCopies < 0)
            {
                return BadRequest(new
                {
                    message = "Available copies should be greater than or equal to 0"
                });
            }

            _bookService.CreateBookItem(book);

            return Ok(new
            {
                message = "Book added successfully"
            });
        }

        // GET: api/books/search?title=clean
        [HttpGet("search")]
        public IActionResult SearchBooks(string title)
        {
            var books = _bookService.SearchBooks(title);

            return Ok(books);
        }
    }
}