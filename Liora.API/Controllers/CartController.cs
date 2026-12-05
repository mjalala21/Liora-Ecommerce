using Liora.Application.DTOs.Cart;
using Liora.Application.Interfaces.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // Add product to cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                var result = await _cartService.AddToCartAsync(userId, dto);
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

        // Get logged-in user's cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _cartService.GetCartAsync(userId);

            return Ok(result);
        }

        // Update cart item quantity
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> UpdateCartItem(
            int productId, UpdateCartItemDto dto)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                var result = await _cartService.UpdateCartItemAsync(
                    userId, productId, dto);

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

        // Remove item from cart
        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> RemoveCartItem(int productId)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _cartService.RemoveCartItemAsync(
                userId, productId);

            if (!result)
                return NotFound(new { message = "Cart item not found." });

            return Ok(new { message = "Product removed from cart." });
        }
    }
}