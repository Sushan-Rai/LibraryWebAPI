using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IBookRepository<K>
    {
        public Book CreateBook(Book item);
        public Book? GetBookById(K key);
        public List<Book>? GetBooks();
        public List<Book>? SearchBooks(string word);

    }

}
