using Ecommerce.Models;

namespace Ecommerce.Repositories.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();

        Product GetProductById(int id);

        void AddProduct(Product product);

        void UpdateProduct(int id, Product product);

        void DeleteProduct(int id);
    }
}