using EFCoreDBFirstDemo.Model;
namespace EFCoreDBFirstDemo.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int productId);
    }
}
