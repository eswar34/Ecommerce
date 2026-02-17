using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.Repositories;
using Ecommerce.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
namespace Ecommerce.Repository
{
    public class UserProductRepository : IUserProductRepository

    {
        private readonly AppDbContext _context;

        public UserProductRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Product>> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return products;
        }

        public  async Task<Product> GetProductById(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            return product;

        }

       
    }
}
