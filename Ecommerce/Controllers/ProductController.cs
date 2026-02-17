using Ecommerce.Models;
using Ecommerce.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Ecommerce.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // ✅ List
        public IActionResult Index()
        {
            var products = _service.GetAllProducts();
            return View(products);
        }

        // ✅ Create GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // ✅ Create POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Product product)
        {
            _service.AddProduct(product);
            return RedirectToAction("Index");
        }

        // ✅ Edit GET
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var product = _service.GetProductById(id);
            return View(product);
        }

        // ✅ Edit POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, Product product)
        {
            _service.UpdateProduct(id, product);
            return RedirectToAction("Index");
        }

        // ✅ Delete
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            _service.DeleteProduct(id);
            return RedirectToAction("Index");
        }
    }
}