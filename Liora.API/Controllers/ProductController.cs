using Liora.Application.DTOs.Products;
using Liora.Application.Interfaces.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Liora.Domain.Entities;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IValidator<CreateProductDto> _validator;
        private readonly IValidator<UpdateProductDto> _updateValidator;
        

        public ProductController(IProductRepository productRepository, 
            IValidator<CreateProductDto> validator,
            IValidator<UpdateProductDto> updateValidator)
        {
            _productRepository = productRepository;
            _validator = validator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            return Ok(product);

        }
        [HttpPost]
        public async Task<IActionResult> CreateProductAsync(CreateProductDto dto)
        {
            var validateResult = await _validator.ValidateAsync(dto);

            if (!validateResult.IsValid)
            {
                return BadRequest(validateResult.Errors);
            }

            var product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                OriginalPrice = dto.OriginalPrice,
                Image = dto.Image,
                Material = dto.Material,
                Description = dto.Description,
                Stock = dto.Stock,
                Active = dto.Active,
                Featured = dto.Featured,
            };

            await _productRepository.CreateProductAsync(product);

            return Ok(product);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var ValidateResult = await _updateValidator.ValidateAsync(dto);
            if (!ValidateResult.IsValid)
            {
                return BadRequest(ValidateResult.Errors);
            }

            var existingProduct = await _productRepository.GetProductByIdAsync(id);

            if (existingProduct == null)
            {
                return NotFound("Product not found.");
            }

            existingProduct.Name = dto.Name;
            existingProduct.Category = dto.Category;
            existingProduct.Price = dto.Price;
            existingProduct.OriginalPrice = dto.OriginalPrice;
            existingProduct.Image = dto.Image;
            existingProduct.Material = dto.Material;
            existingProduct.Description = dto.Description;
            existingProduct.Stock = dto.Stock;
            existingProduct.Active = dto.Active;
            existingProduct.Featured = dto.Featured;

            await _productRepository.UpdateProductAsync(existingProduct);

            return Ok("Product updated successfully.");

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            await _productRepository.DeleteProductAsync(id);

            return Ok("Product deleted successfully.");
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchProductAsync([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest("searchTerm is required.");
            }
            var products = await _productRepository.SearchProductAsync(searchTerm.Trim());

            return Ok(products);
        }
        [HttpGet("Category")]
        public async Task<IActionResult> GetProductByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return BadRequest("Category is Requred");
            var products = await _productRepository.GetProductByCategoryAsync(category.Trim());

            return Ok(products);
        }
        [HttpGet("Price-Range")]
        public async Task<IActionResult> GetProductyByPriceRange(decimal minPrice, decimal maxPrice)
        {
            if(minPrice <0 || maxPrice < minPrice)
            {
                return BadRequest("Invalid Price Range");
            }
            var products = await _productRepository.GetProductByPriceRangeAsync(minPrice, maxPrice);

            return Ok(products);
        }

        [HttpGet("sort")]
        public async Task<IActionResult> SortProductsAsync([FromQuery] string sortBy)
        {
            var products = await _productRepository.SortProductsAsync(sortBy);

            return Ok(products);
        }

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

            var result = await _productRepository
                .GetPagedProductsAsync(pageNumber, pageSize);

            return Ok(result);
        }
        [HttpGet("featured")]
        public async Task<IActionResult> GetFeaturedProductsAsync()
        {
            var products = await _productRepository.GetFeaturedProductsAsync();

            return Ok(products);
        }
   
    }
   
}
