using Liora.Domain.Entities;
using CartEntity = Liora.Domain.Entities.Cart;

namespace Liora.Application.Interfaces.Cart
{
    public interface ICartRepository
    {
        Task<CartEntity?> GetCartByUserIdAsync(int userId);

        Task<CartEntity> CreateCartAsync(int userId);

        Task<CartItem?> GetCartItemAsync(int cartId, int productId);

        Task<CartItem> AddCartItemAsync(CartItem cartItem);

        Task UpdateCartItemAsync(CartItem cartItem);

        Task<bool> RemoveCartItemAsync(int cartId, int productId);
        Task<Product?> GetProductByIdAsync(int productId);
    }
}