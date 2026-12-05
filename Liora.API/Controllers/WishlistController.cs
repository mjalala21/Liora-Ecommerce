using Liora.Application.DTOs.Wishlist;
using Liora.Application.Interfaces.Wishlist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // Add product to wishlist
        [HttpPost]
        public async Task<IActionResult> AddToWishlist(AddWishlistDto dto)
        {
            try
            {
                var userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var result = await _wishlistService.AddToWishlistAsync(userId, dto);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // Get logged-in user's wishlist
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _wishlistService.GetWishlistAsync(userId);

            return Ok(result);
        }

        // Remove product from wishlist
        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> RemoveFromWishlist(int productId)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _wishlistService.RemoveFromWishlistAsync(
                userId, productId);

            if (!result)
                return NotFound(new { message = "Wishlist item not found." });

            return Ok(new { message = "Product removed from wishlist." });
        }
    }
}           