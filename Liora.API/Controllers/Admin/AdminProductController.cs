
using Liora.Application.DTOs.Products;
using Liora.Application.Interfaces.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Liora.API.Controllers.Admin
{
    [Route("api/admin/products")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public AdminProductController(IProductService productService)
        {
            _productService = productService;
        }

        // 1. Get all products, including inactive products
        // Supports search and status filtering
        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync(
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool? active = null)
        {
            var products = await _productService
                .GetAllProductsForAdminAsync(searchTerm, active);

            return Ok(products);
        }

        // 2. Get product by ID, including inactive products
        [HttpGet("{id:int}", Name = "GetAdminProductById")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            return Ok(product);
        }

        // 3. Create product
        [HttpPost]
        public async Task<IActionResult> CreateProductAsync(
            [FromBody] CreateProductDto dto)
        {
            var product = await _productService.CreateProductAsync(dto);

            return CreatedAtRoute(
                "GetAdminProductById",
                new { id = product.Id },
                product);
        }

        // 4. Update product
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProductAsync(
            int id,
            [FromBody] UpdateProductDto dto)
        {
            await _productService.UpdateProductAsync(id, dto);

            return Ok("Product updated successfully.");
        }

        // 5. Deactivate product
        // We preserve the product record
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeactivateProductAsync(int id)
        {
            await _productService.DeactivateProductAsync(id);

            return Ok("Product deactivated successfully.");
        }

        // 6. Activate product
        [HttpPut("{id:int}/activate")]
        public async Task<IActionResult> ActivateProductAsync(int id)
        {
            await _productService.ActivateProductAsync(id);

            return Ok("Product activated successfully.");
        }

        // 7. Update product stock
        [HttpPut("{id:int}/stock")]
        public async Task<IActionResult> UpdateProductStockAsync(
            int id,
            [FromBody] UpdateProductStockDto dto)
        {
            await _productService.UpdateProductStockAsync(id, dto);

            return Ok("Product stock updated successfully.");
        }
    }
}
