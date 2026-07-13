using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderRepository _repo;

        public OrdersController(IOrderRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var orders = _repo.GetAllOrders();
            return View(orders);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Orders order)
        {
            if (ModelState.IsValid)
            {
                _repo.AddOrder(order);
                TempData["Success"] = "Order created successfully!";
                return RedirectToAction("Index");
            }
            return View(order);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var order = _repo.GetOrderById(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Orders order)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateOrder(order);
                TempData["Success"] = "Order updated successfully!";
                return RedirectToAction("Index");
            }
            return View(order);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteOrder(id);
            TempData["Success"] = "Order deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
