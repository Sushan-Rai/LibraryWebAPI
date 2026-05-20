using LibraryManagement.Models;
using LibraryManagement.Repository;
using LibraryManagement.Exceptions;
using System.Collections.Generic;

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
            if (string.IsNullOrWhiteSpace(bookRequest.Title))
            {
                throw new ValidationException("Book title should not be empty");
            }

            if (string.IsNullOrWhiteSpace(bookRequest.Author))
            {
                throw new ValidationException("Author name should not be empty");
            }

            if (bookRequest.AvailableCopies < 0)
            {
                throw new ValidationException("Available copies should be greater than or equal to 0");
            }

            var bookResponse = _bookRepository.CreateBook(bookRequest);
            return bookResponse;
        }

        public Book GetBookItemById(int key)
        {
            var bookResponse = _bookRepository.GetBookById(key);
            if (bookResponse == null)
            {
                throw new BookNotFoundException(key);
            }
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
