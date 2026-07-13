using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieRepository _repo;

        public MoviesController(IMovieRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var movies = _repo.GetAllMovies();
            return View(movies);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Movies movie)
        {
            if (ModelState.IsValid)
            {
                _repo.AddMovie(movie);
                TempData["Success"] = "Movie created successfully!";
                return RedirectToAction("Index");
            }
            return View(movie);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var movie = _repo.GetMovieById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Movies movie)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateMovie(movie);
                TempData["Success"] = "Movie updated successfully!";
                return RedirectToAction("Index");
            }
            return View(movie);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteMovie(id);
            TempData["Success"] = "Movie deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
