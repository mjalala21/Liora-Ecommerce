using Liora.Application.Interfaces.Cart;
using Liora.Domain.Entities;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Cart
{
    public class CartRepository : ICartRepository
    {
        private readonly LioraDbContext _context;

        public CartRepository(LioraDbContext context)
        {
            _context = context;
        }

        // Get cart with its items and products
        public async Task<Domain.Entities.Cart?> GetCartByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        // Create a new cart for a user
        public async Task<Domain.Entities.Cart> CreateCartAsync(int userId)
        {
            var cart = new Domain.Entities.Cart
            {
                UserId = userId
            };

            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();

            return cart;
        }

        // Find a particular product in the cart
        public async Task<CartItem?> GetCartItemAsync(int cartId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cartId &&
                    ci.ProductId == productId);
        }

        // Add a new item
        public async Task<CartItem> AddCartItemAsync(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();

            return cartItem;
        }

        // Update an existing item
        public async Task UpdateCartItemAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();
        }

        // Remove an item
        public async Task<bool> RemoveCartItemAsync(int cartId, int productId)
        {
            var cartItem = await GetCartItemAsync(cartId, productId);

            if (cartItem == null)
                return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);
        }
    }
}
