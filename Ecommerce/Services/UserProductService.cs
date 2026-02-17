using Ecommerce.Models;
using Ecommerce.Repository;
using Ecommerce.Repository.IRepository;
using Ecommerce.Services.IServices;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
namespace Ecommerce.Services
{
    public class UserProductService : IUserProductService
    {
        private readonly UserProductRepository _userPro;
        public UserProductService(UserProductRepository userrepo)
        {
            _userPro = userrepo;
        }
        
        public async Task<List<Product>> GetMyProducts()
        {
            var res = await _userPro.GetAllProducts();
            return res;
        }
        public async Task<Product> GetProductByTheId(int id)
        {
            var res = await _userPro.GetProductById(id);
            return res;
        }
    }
}
