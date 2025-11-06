using EFCoreDBFirstDemo.Interfaces;
using EFCoreDBFirstDemo.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreDBFirstDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        IProductService _productService;
        public ProductController(ILogger<ProductController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        [HttpGet]
        public IEnumerable<Product> GetAllProducts()
        {
            // Implementation to retrieve all products
            _logger.LogInformation("Fetching all products");
            return _productService.GetAllProducts();
              
        }

        [HttpPost]
        public Product PostProduct(Product product)
        {
            // Implementation to add a new product
            _logger.LogInformation("Adding a new product");
            return _productService.AddProduct(product);
        }

        [HttpPut]
        public IActionResult PutProduct(Product product)
        {
            // Implementation to update an existing product
            _productService.UpdateProduct(product);
            return Ok();
        }

        [HttpDelete("{productId}")] 
        public IActionResult DeleteProduct(int productId)
        {
            // Implementation to delete a product by ID
            _productService.DeleteProduct(productId);
            return Ok();
        }
    }
}
