using Liora.Application.DTOs.Cart;
using Liora.Application.Interfaces.Cart;
using Liora.Domain.Entities;

namespace Liora.Application.Services.Cart
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        // Add product to cart
        public async Task<CartResponseDto> AddToCartAsync(
            int userId, AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var product = await _cartRepository.GetProductByIdAsync(dto.ProductId);

            if (product == null || !product.Active)
                throw new KeyNotFoundException("Product not found or unavailable.");

            if (product.Stock < dto.Quantity)
                throw new InvalidOperationException("Insufficient stock.");

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
                cart = await _cartRepository.CreateCartAsync(userId);

            var existingItem = await _cartRepository.GetCartItemAsync(
                cart.Id, dto.ProductId);

            CartItem cartItem;

            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + dto.Quantity;

                if (newQuantity > product.Stock)
                    throw new InvalidOperationException("Requested quantity exceeds available stock.");

                existingItem.Quantity = newQuantity;

                await _cartRepository.UpdateCartItemAsync(existingItem);
                cartItem = existingItem;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };

                cartItem = await _cartRepository.AddCartItemAsync(cartItem);
            }

            return MapToDto(cartItem, product);
        }

        // Get cart
        public async Task<List<CartResponseDto>> GetCartAsync(int userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
                return new List<CartResponseDto>();

            return cart.CartItems.Select(item => MapToDto(item, item.Product)).ToList();
        }

        // Update quantity
        public async Task<CartResponseDto> UpdateCartItemAsync(
            int userId, int productId, UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
                throw new KeyNotFoundException("Cart not found.");

            var cartItem = await _cartRepository.GetCartItemAsync(
                cart.Id, productId);

            if (cartItem == null)
                throw new KeyNotFoundException("Cart item not found.");

            var product = await _cartRepository.GetProductByIdAsync(productId);

            if (product == null || !product.Active)
                throw new KeyNotFoundException("Product is unavailable.");

            if (dto.Quantity > product.Stock)
                throw new InvalidOperationException("Requested quantity exceeds available stock.");

            cartItem.Quantity = dto.Quantity;

            await _cartRepository.UpdateCartItemAsync(cartItem);

            return MapToDto(cartItem, product);
        }

        // Remove item
        public async Task<bool> RemoveCartItemAsync(int userId, int productId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
                return false;

            return await _cartRepository.RemoveCartItemAsync(
                cart.Id, productId);
        }

        // Map entity to DTO
        private static CartResponseDto MapToDto(CartItem item, Product product)
        {
            return new CartResponseDto
            {
                Id = item.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Image = product.Image,
                UnitPrice = product.Price,
                Quantity = item.Quantity,
                LineTotal = product.Price * item.Quantity
            };
        }
    }
}