using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NashelServer.DataBase.Entities;
using NashelServer.Models.DTOs;
using NashelServer.Services;

namespace NashelServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetProductAsync(id, cancellationToken);
            return product != null
                ? Ok(product)
                : NotFound(new { error = "Product not found" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts(CancellationToken cancellationToken)
        {
            var products = await _productService.GetAllProductsAsync(cancellationToken);
            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto product, CancellationToken cancellationToken)
        {
            var createdProduct = await _productService.CreateProductAsync(product, cancellationToken);
            return Ok(createdProduct);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductDto product, CancellationToken cancellationToken)
        {
            var updatedProduct = await _productService.UpdateProductAsync(id, product, cancellationToken);
            return updatedProduct != null
                ? Ok(updatedProduct)
                : NotFound(new { error = "Product not found" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _productService.DeleteAsync(id, cancellationToken);
            return deleted
                ? Ok(new { message = "Product deleted successfully" })
                : NotFound(new { error = "Product not found" });
        }
    }
}
