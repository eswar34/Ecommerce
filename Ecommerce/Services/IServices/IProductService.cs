using Ecommerce.Models;

namespace Ecommerce.Services.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAllProducts();

        Product GetProductById(int id);

        void AddProduct(Product product);

        void UpdateProduct(int id, Product product);

        void DeleteProduct(int id);
    }
}