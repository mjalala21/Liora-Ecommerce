using Liora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.Interfaces.Wishlist
{
    public interface IWishlistRepository
    {
        Task<WishlistItem> AddToWishlistAsync(int userId, int productId);

        Task<List<WishlistItem>> GetWishlistByUserIdAsync(int userId);

        Task<bool> RemoveFromWishlistAsync(int userId, int productId);
        Task<bool> ProductExistsAsync(int productId);
        Task<bool> WishlistItemExistsAsync(int userId, int productId);
    }
}
