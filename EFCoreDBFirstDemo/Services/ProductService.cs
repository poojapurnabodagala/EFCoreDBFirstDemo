using EFCoreDBFirstDemo.Context;
using EFCoreDBFirstDemo.Interfaces;
using EFCoreDBFirstDemo.Model;
using System.Reflection;

namespace EFCoreDBFirstDemo.Services
{
    public class ProductService: IProductService
    {
        ProductContext _context;
        public ProductService(ProductContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.ToList();

        }
        public Product AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
        }

        public void UpdateProduct(Product product)
        {
        }

        public void DeleteProduct(int productId)
        {
        }

    }
}
