using Liora.Application.Interfaces.Products;
using Microsoft.AspNetCore.Mvc;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // 1. Get all active products
        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var products = await _productService.GetAllProductsAsync();

            return Ok(products);
        }

        // 2. Get active product by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product = await _productService.GetActiveProductByIdAsync(id);

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            return Ok(product);
        }

        // 3. Search active products
        [HttpGet("search")]
        public async Task<IActionResult> SearchProductAsync(
            [FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest("searchTerm is required.");
            }

            var products = await _productService.SearchProductAsync(
                searchTerm.Trim());

            return Ok(products);
        }

        // 4. Filter products by category
        [HttpGet("category")]
        public async Task<IActionResult> GetProductByCategoryAsync(
            [FromQuery] string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest("Category is required.");
            }

            var products = await _productService.GetProductByCategoryAsync(
                category.Trim());

            return Ok(products);
        }

        // 5. Filter products by price range
        [HttpGet("price-range")]
        public async Task<IActionResult> GetProductByPriceRangeAsync(
            [FromQuery] decimal minPrice,
            [FromQuery] decimal maxPrice)
        {
            if (minPrice < 0 || maxPrice < minPrice)
            {
                return BadRequest("Invalid price range.");
            }

            var products = await _productService.GetProductByPriceRangeAsync(
                minPrice, maxPrice);

            return Ok(products);
        }

        // 6. Sort products
        [HttpGet("sort")]
        public async Task<IActionResult> SortProductsAsync(
            [FromQuery] string sortBy)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return BadRequest("sortBy is required.");
            }

            var products = await _productService.SortProductsAsync(sortBy);

            return Ok(products);
        }

        // 7. Get paginated products
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedProductsAsync(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(
                    "Page number must be at least 1 and page size must be between 1 and 100.");
            }

            var result = await _productService.GetPagedProductsAsync(
                pageNumber, pageSize);

            return Ok(result);
        }

        // 8. Get featured products
        [HttpGet("featured")]
        public async Task<IActionResult> GetFeaturedProductsAsync()
        {
            var products = await _productService.GetFeaturedProductsAsync();

            return Ok(products);
        }
    }
}