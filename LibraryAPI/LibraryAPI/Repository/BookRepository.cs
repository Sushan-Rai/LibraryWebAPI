using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public class BookRepository : IBookRepository<int>
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context) {
            _context = context;
        }

        public Book CreateBook(Book item)
        {
            _context.Add(item);
            _context.SaveChanges();
            return item;
        }

        public Book? GetBookById(int key)
        {
            return _context
                .Book
                .SingleOrDefault(b => b.BookId == key);
        }

        public List<Book>? GetBooks()
        {
            return _context.Book.ToList();
        }

        public List<Book>? SearchBooks(string word)
        {
            return _context.Book
                           .Where(b => b.Title.Contains(word))
                           .ToList();
        }
    }
}
