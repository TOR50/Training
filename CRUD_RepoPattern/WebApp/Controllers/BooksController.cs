using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _repo;

        public BooksController(IBookRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var books = _repo.GetAllBooks();
            return View(books);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Books book)
        {
            if (ModelState.IsValid)
            {
                _repo.AddBook(book);
                TempData["Success"] = "Book created successfully!";
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var book = _repo.GetBookById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Books book)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateBook(book);
                TempData["Success"] = "Book updated successfully!";
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteBook(id);
            TempData["Success"] = "Book deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
