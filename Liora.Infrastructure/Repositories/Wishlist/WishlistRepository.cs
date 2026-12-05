using Liora.Application.Interfaces.Wishlist;
using Liora.Domain.Entities;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Wishlist
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly LioraDbContext _context;

        public WishlistRepository(LioraDbContext context)
        {
            _context = context;
        }

        // Add product to wishlist
        public async Task<WishlistItem> AddToWishlistAsync(int userId, int productId)
        {
            var wishlistItem = new WishlistItem
            {
                UserId = userId,
                ProductId = productId
            };

            await _context.WishlistItems.AddAsync(wishlistItem);
            await _context.SaveChangesAsync();

            return await _context.WishlistItems
                .Include(w => w.Product)
                .FirstAsync(w => w.Id == wishlistItem.Id);
        }

        // Get user's wishlist
        public async Task<List<WishlistItem>> GetWishlistByUserIdAsync(int userId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        // Remove product from wishlist
        public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
        {
            var wishlistItem = await _context.WishlistItems
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId &&
                    w.ProductId == productId);

            if (wishlistItem == null)
                return false;

            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ProductExistsAsync(int productId)
        {
            return await _context.Products
                .AnyAsync(p => p.Id == productId);
        }
        public async Task<bool> WishlistItemExistsAsync(int userId, int productId)
        {
            return await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}