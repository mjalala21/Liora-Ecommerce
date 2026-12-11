using System;
using System.Collections.Generic;
using Liora.Domain.Entities;
using Liora.Application.DTOs.Common;

namespace Liora.Application.Interfaces.Products
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task CreateProductAsync(Product product);
        Task<Product?> UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);

        Task<List<Product>> SearchProductAsync(string searchTerm);
        Task<List<Product>> GetProductByCategoryAsync(string category);
        Task<List<Product>> GetProductByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<List<Product>> SortProductsAsync(string sortBy);
        Task<PagedResult<Product>> GetPagedProductsAsync(int pageNumber, int pageSize);
        Task<List<Product>> GetFeaturedProductsAsync();
        Task<List<Product>> GetAllProductsForAdminAsync(
    string? searchTerm,
    bool? active);
        Task<Product?> GetActiveProductByIdAsync(int id);
    }
}
