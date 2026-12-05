using Liora.Application.DTOs.Cart;

namespace Liora.Application.Interfaces.Cart
{
    public interface ICartService
    {
        Task<CartResponseDto> AddToCartAsync(int userId, AddToCartDto dto);

        Task<List<CartResponseDto>> GetCartAsync(int userId);

        Task<CartResponseDto> UpdateCartItemAsync(
            int userId,
            int productId,
            UpdateCartItemDto dto);

        Task<bool> RemoveCartItemAsync(int userId, int productId);
    }
}
