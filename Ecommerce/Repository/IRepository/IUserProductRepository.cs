using Ecommerce.Models;

namespace Ecommerce.Repository.IRepository
{
    public interface IUserProductRepository
    {
        Task <List<Product>> GetAllProducts();
        Task <Product> GetProductById(int id);

    }
}
