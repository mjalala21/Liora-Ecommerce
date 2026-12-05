using Liora.Application.DTOs.Wishlist;

namespace Liora.Application.Interfaces.Wishlist
{
    public interface IWishlistService
    {
        Task<WishlistResponseDto> AddToWishlistAsync(int userId, AddWishlistDto dto);

        Task<List<WishlistResponseDto>> GetWishlistAsync(int userId);

        Task<bool> RemoveFromWishlistAsync(int userId, int productId);
    }
}