using Liora.Application.DTOs.Products;
using Liora.Application.Interfaces.Products;
using Liora.Domain.Entities;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Liora.Application.DTOs.Common;
using System.Reflection.Metadata.Ecma335;


namespace Liora.Infrastructure.Repositories.Products
{
    public class ProductRepository : IProductRepository

    {
        private readonly LioraDbContext _context;
         
        public ProductRepository(LioraDbContext context)
        {
            _context = context;
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Where(p=>p.Active).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task CreateProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);

            await _context.SaveChangesAsync();
        }

        public async Task<Product?> UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);

            await _context.SaveChangesAsync();

            return product;
        }
        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Product>> SearchProductAsync(string searchTerm)
        {
            var products = await _context.Products
                .Where(p => p.Active && p.Name.Contains(searchTerm)).ToListAsync();
            return products;
        }

        public async Task<List<Product>> GetProductByCategoryAsync(string category)
        {
            var products = await _context.Products
                .Where(p=>p.Active && p.Category == category).ToListAsync();

            return products;
        }

        public async Task<List<Product>> GetProductByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            var products = await _context.Products
                .Where(p => p.Active && p.Price <= maxPrice && p.Price >= minPrice)
                .ToListAsync();

            return products;
        }

        public async Task<List<Product>> SortProductsAsync(string sortBy)
        {
            var query = _context.Products.Where(p => p.Active);

            query = sortBy.ToLower() switch
            {
                "priceasc" => query.OrderBy(p => p.Price),
                "pricedesc" => query.OrderByDescending(p => p.Price),
                "nameasc" => query.OrderBy(p => p.Name),
                "namedesc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id)
            };

            return await query.ToListAsync();
        }

        public async Task<PagedResult<Product>> GetPagedProductsAsync(
    int pageNumber, int pageSize)
        {
            var query = _context.Products
                .Where(p => p.Active);

            // Get total number of active products
            var totalCount = await query.CountAsync();

            // Calculate how many products to skip
            var skip = (pageNumber - 1) * pageSize;

            // Get products for the requested page
            var products = await query
                .OrderBy(p => p.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // Return products with pagination details
            return new PagedResult<Product>
            {
                Items = products,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await _context.Products
                .Where(p => p.Active && p.Featured)
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllProductsForAdminAsync(
       string? searchTerm,
       bool? active)
        {
            var query = _context.Products.AsQueryable();

            // Search products by name, category or material
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.Category.Contains(searchTerm) ||
                    p.Material.Contains(searchTerm));
            }

            // Filter by active or inactive status
            if (active.HasValue)
            {
                query = query.Where(p => p.Active == active.Value);
            }

            return await query
                .OrderBy(p => p.Id)
                .ToListAsync();
        }
        public async Task<Product?> GetActiveProductByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.Active);
        }
    }
}
