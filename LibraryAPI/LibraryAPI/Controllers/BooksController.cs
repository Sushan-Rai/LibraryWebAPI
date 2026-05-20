using LibraryManagement.Models;
using LibraryManagement.Service;
using LibraryManagement.Exceptions;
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
            try
            {
                var book = _bookService.GetBookItemById(id);
                return Ok(book);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/books
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            try
            {
                _bookService.CreateBookItem(book);

                return Ok(new
                {
                    message = "Book added successfully"
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/books/search?title=word
        [HttpGet("search")]
        public IActionResult SearchBooks(string title)
        {
            var books = _bookService.SearchBooks(title);

            return Ok(books);
        }
    }
}