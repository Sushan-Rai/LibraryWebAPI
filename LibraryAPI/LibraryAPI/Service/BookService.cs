using LibraryManagement.Models;
using LibraryManagement.Repository;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibraryManagement.Service
{
    public class BookService : IBookService
    {
        protected readonly IBookRepository<int> _bookRepository;

        public BookService(IBookRepository<int> bookRepository)
        {
            _bookRepository = bookRepository;
        }
        public Book CreateBookItem(Book bookRequest)
        {
            var bookResponse = _bookRepository.CreateBook(bookRequest);
            return bookResponse;
        }

        public Book? GetBookItemById(int key)
        {
            var bookResponse = _bookRepository.GetBookById(key);
            return bookResponse;
        }

        public List<Book> GetBooks()
        {
            var bookResponse = _bookRepository.GetBooks();
            return bookResponse ?? new List<Book>();
        }

        public List<Book> SearchBooks(string word)
        {
            var bookResponse = _bookRepository.SearchBooks(word);
            return bookResponse ?? new List<Book>();
        }
    }
}
