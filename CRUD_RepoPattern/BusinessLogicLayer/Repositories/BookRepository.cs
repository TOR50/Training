using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDb _context;

        public BookRepository(AppDb context)
        {
            _context = context;
        }

        public IEnumerable<Books> GetAllBooks() => _context.Books.ToList();

        public Books GetBookById(int id) => _context.Books.Find(id);

        public void AddBook(Books book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(Books book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
    }
}
