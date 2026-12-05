using Liora.Application.DTOs.Wishlist;
using Liora.Application.Interfaces.Wishlist;

namespace Liora.Application.Services.Wishlist
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistService(IWishlistRepository wishlistRepository)
        {
            _wishlistRepository = wishlistRepository;
        }

        // Add product to wishlist
        public async Task<WishlistResponseDto> AddToWishlistAsync(
            int userId, AddWishlistDto dto)
        {
            // Check whether product exists
            if (!await _wishlistRepository.ProductExistsAsync(dto.ProductId))
            {
                throw new KeyNotFoundException("Product not found.");
            }

            // Check for duplicate
            if (await _wishlistRepository.WishlistItemExistsAsync(userId, dto.ProductId))
            {
                throw new InvalidOperationException("Product already exists in your wishlist.");
            }

            var item = await _wishlistRepository.AddToWishlistAsync(userId, dto.ProductId);

            return new WishlistResponseDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Price = item.Product.Price,
                Image = item.Product.Image,
                CreatedAt = item.CreatedAt
            };
        }

        // Get user's wishlist
        public async Task<List<WishlistResponseDto>> GetWishlistAsync(int userId)
        {
            var items = await _wishlistRepository.GetWishlistByUserIdAsync(userId);

            return items.Select(item => new WishlistResponseDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Price = item.Product.Price,
                Image = item.Product.Image,
                CreatedAt = item.CreatedAt
            }).ToList();
        }

        // Remove product from wishlist
        public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
        {
            return await _wishlistRepository.RemoveFromWishlistAsync(userId, productId);
        }
    }
}