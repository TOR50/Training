using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var users = _repo.GetAllUsers();
            return View(users);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Users user)
        {
            if (ModelState.IsValid)
            {
                _repo.AddUser(user);
                TempData["Success"] = "User created successfully!";
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var user = _repo.GetUserById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Users user)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateUser(user);
                TempData["Success"] = "User updated successfully!";
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteUser(id);
            TempData["Success"] = "User deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
