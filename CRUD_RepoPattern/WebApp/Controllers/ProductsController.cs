using BusinessLogicLayer.Models;
using BusinessLogicLayer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductsController(IProductRepository repo)
        {
            _repo = repo;
        }

        // READ: Display all
        public IActionResult Index()
        {
            var products = _repo.GetAllProducts();
            return View(products);
        }

        // CREATE: Get View
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Post Data
        [HttpPost]
        public IActionResult Create(Products product)
        {
            if (ModelState.IsValid)
            {
                _repo.AddProduct(product);
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // EDIT: Get View
        public IActionResult Edit(int id)
        {
            var product = _repo.GetProductById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // EDIT: Post Data
        [HttpPost]
        public IActionResult Edit(Products product)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateProduct(product);
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _repo.DeleteProduct(id);
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
