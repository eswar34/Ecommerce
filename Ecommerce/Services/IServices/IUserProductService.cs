using Ecommerce.Models;
namespace Ecommerce.Services.IServices
{
    public interface IUserProductService
    {
        Task <List<Product>> GetMyProducts();
        Task<Product> GetProductByTheId(int id);
    }
}
