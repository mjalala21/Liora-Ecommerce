
using FluentValidation;
using Liora.Application.DTOs.Products;
using Liora.Application.DTOs.Common;
using Liora.Application.Interfaces.Products;
using Liora.Domain.Entities;

namespace Liora.Application.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IValidator<CreateProductDto> _validator;
        private readonly IValidator<UpdateProductDto> _updateValidator;
        private readonly IValidator<UpdateProductStockDto> _stockValidator;

        public ProductService(
            IProductRepository productRepository,
            IValidator<CreateProductDto> validator,
            IValidator<UpdateProductDto> updateValidator,
            IValidator<UpdateProductStockDto> stockValidator)
        {
            _productRepository = productRepository;
            _validator = validator;
            _updateValidator = updateValidator;
            _stockValidator = stockValidator;
        }

        // Get all active products
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllProductsAsync();
        }

        // Get product by ID (including inactive products)
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetProductByIdAsync(id);
        }

        // Create product
        public async Task<Product> CreateProductAsync(CreateProductDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var product = new Product
            {
                Name = dto.Name.Trim(),
                Category = dto.Category.Trim(),
                Price = dto.Price,
                OriginalPrice = dto.OriginalPrice,
                Image = dto.Image,
                Material = dto.Material.Trim(),
                Description = dto.Description,
                Stock = dto.Stock,
                Active = dto.Active,
                Featured = dto.Featured
            };

            await _productRepository.CreateProductAsync(product);

            return product;
        }

        // Update product details
        public async Task<Product> UpdateProductAsync(
            int id,
            UpdateProductDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingProduct =
                await _productRepository.GetProductByIdAsync(id);

            if (existingProduct == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            existingProduct.Name = dto.Name.Trim();
            existingProduct.Category = dto.Category.Trim();
            existingProduct.Price = dto.Price;
            existingProduct.OriginalPrice = dto.OriginalPrice;
            existingProduct.Image = dto.Image;
            existingProduct.Material = dto.Material.Trim();
            existingProduct.Description = dto.Description;
            existingProduct.Stock = dto.Stock;
            existingProduct.Featured = dto.Featured;

            await _productRepository.UpdateProductAsync(existingProduct);

            return existingProduct;
        }

        // Deactivate product instead of permanently deleting it
        public async Task DeactivateProductAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            product.Active = false;

            await _productRepository.UpdateProductAsync(product);
        }

        // Activate product
        public async Task ActivateProductAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            product.Active = true;

            await _productRepository.UpdateProductAsync(product);
        }

        // Search products
        public async Task<List<Product>> SearchProductAsync(string searchTerm)
        {
            return await _productRepository.SearchProductAsync(
                searchTerm.Trim());
        }

        // Filter products by category
        public async Task<List<Product>> GetProductByCategoryAsync(string category)
        {
            return await _productRepository.GetProductByCategoryAsync(
                category.Trim());
        }

        // Filter products by price range
        public async Task<List<Product>> GetProductByPriceRangeAsync(
            decimal minPrice,
            decimal maxPrice)
        {
            return await _productRepository.GetProductByPriceRangeAsync(
                minPrice,
                maxPrice);
        }

        // Sort products
        public async Task<List<Product>> SortProductsAsync(string sortBy)
        {
            return await _productRepository.SortProductsAsync(sortBy);
        }

        // Pagination
        public async Task<PagedResult<Product>> GetPagedProductsAsync(
            int pageNumber,
            int pageSize)
        {
            return await _productRepository.GetPagedProductsAsync(
                pageNumber,
                pageSize);
        }

        // Get featured products
        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await _productRepository.GetFeaturedProductsAsync();
        }

        // Get all products for Admin, including inactive products
        public async Task<List<Product>> GetAllProductsForAdminAsync(
            string? searchTerm,
            bool? active)
        {
            return await _productRepository.GetAllProductsForAdminAsync(
                searchTerm,
                active);
        }

        // Get only active product by ID
        public async Task<Product?> GetActiveProductByIdAsync(int id)
        {
            return await _productRepository.GetActiveProductByIdAsync(id);
        }

        // Update product stock
        public async Task UpdateProductStockAsync(
            int id,
            UpdateProductStockDto dto)
        {
            var validationResult = await _stockValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            product.Stock = dto.Stock;

            await _productRepository.UpdateProductAsync(product);
        }
    }
}
