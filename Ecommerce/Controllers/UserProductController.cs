using Microsoft.AspNetCore.Mvc;
using Ecommerce.Services.IServices;
namespace Ecommerce.Controllers
{
    public class UserProductController : Controller
    {
        private readonly IUserProductService _userProductService;
        public UserProductController(IUserProductService userProductService)
        {
            _userProductService = userProductService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _userProductService.GetMyProducts();
            return View(products);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var products = await _userProductService.GetProductByTheId(id);
            if(products == null)
            {
                return Ok("No product found with the given ID.");
            }
            return Ok(products);
        }
    }
}
