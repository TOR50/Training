using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskRepository _repo;

        public TasksController(ITaskRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var tasks = _repo.GetAllTasks();
            return View(tasks);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Tasks task)
        {
            if (ModelState.IsValid)
            {
                _repo.AddTask(task);
                TempData["Success"] = "Task created successfully!";
                return RedirectToAction("Index");
            }
            return View(task);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var task = _repo.GetTaskById(id);
            if (task == null) return NotFound();
            return View(task);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Tasks task)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateTask(task);
                TempData["Success"] = "Task updated successfully!";
                return RedirectToAction("Index");
            }
            return View(task);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteTask(id);
            TempData["Success"] = "Task deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
