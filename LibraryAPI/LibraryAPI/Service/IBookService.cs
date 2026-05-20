using LibraryManagement.Models;

namespace LibraryManagement.Service
{
    public interface IBookService
    {
        public Book CreateBookItem(Book bookRequest);
        public Book? GetBookItemById(int key);
        public List<Book> GetBooks();

        public List<Book> SearchBooks(string word);
    }
}
