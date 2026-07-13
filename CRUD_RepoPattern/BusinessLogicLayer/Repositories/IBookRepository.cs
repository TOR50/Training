using BusinessLogicLayer.Models;
using System.Collections.Generic;

namespace BusinessLogicLayer.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Books> GetAllBooks();
        Books GetBookById(int id);
        void AddBook(Books book);
        void UpdateBook(Books book);
        void DeleteBook(int id);
    }
}
