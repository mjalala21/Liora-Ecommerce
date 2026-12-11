using Liora.Application.DTOs.Products;
using Liora.Application.DTOs.Common;
using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Products
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int id);

        Task<Product> CreateProductAsync(CreateProductDto dto);

        Task<Product> UpdateProductAsync(int id, UpdateProductDto dto);

        Task DeactivateProductAsync(int id);

        Task ActivateProductAsync(int id);

        Task<List<Product>> SearchProductAsync(string searchTerm);

        Task<List<Product>> GetProductByCategoryAsync(string category);

        Task<List<Product>> GetProductByPriceRangeAsync(
            decimal minPrice, decimal maxPrice);

        Task<List<Product>> SortProductsAsync(string sortBy);

        Task<PagedResult<Product>> GetPagedProductsAsync(
            int pageNumber, int pageSize);

        Task<List<Product>> GetFeaturedProductsAsync();
        Task<List<Product>> GetAllProductsForAdminAsync(
      string? searchTerm,
      bool? active);
        Task<Product?> GetActiveProductByIdAsync(int id);
        Task UpdateProductStockAsync(int id, UpdateProductStockDto dto);
    }
}