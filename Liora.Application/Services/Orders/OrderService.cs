using Liora.Application.DTOs.Common;
using Liora.Application.DTOs.Orders;
using Liora.Application.Interfaces.Address;
using Liora.Application.Interfaces.Cart;
using Liora.Application.Interfaces.Orders;
using Liora.Application.Interfaces.Orders;
using Liora.Domain.Entities;
using Liora.Domain.Enums;
using FluentValidation;

namespace Liora.Application.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IAddressRepository _addressRepository;

        public OrderService(
            IOrderRepository orderRepository,
            ICartRepository cartRepository,
            IAddressRepository addressRepository)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _addressRepository = addressRepository;
        }

        // CREATE ORDER
        public async Task<OrderResponseDto> CreateOrderAsync(
            int userId, CreateOrderDto dto)
        {
            // Get customer's cart
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null || !cart.CartItems.Any())
                throw new InvalidOperationException("Your cart is empty.");

            // Get selected delivery address
            var address = await _addressRepository
                .GetAddressByIdAsync(dto.AddressId, userId);

            if (address == null)
                throw new KeyNotFoundException("Address not found.");

            // Validate products and stock before creating the order
            foreach (var item in cart.CartItems)
            {
                if (!item.Product.Active)
                    throw new InvalidOperationException(
                        $"{item.Product.Name} is no longer available.");

                if (item.Quantity > item.Product.Stock)
                    throw new InvalidOperationException(
                        $"Insufficient stock for {item.Product.Name}.");
            }

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                OrderDate = DateTime.UtcNow,

                // Save delivery address snapshot
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                AddressLine = address.AddressLine,
                City = address.City,
                State = address.State,
                PostalCode = address.PostalCode,
                Country = address.Country,

                OrderItems = new List<OrderItem>()
            };

            // Create order items and calculate total
            foreach (var item in cart.CartItems)
            {
                var lineTotal = item.Product.Price * item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    ProductImage = item.Product.Image,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price,
                    LineTotal = lineTotal
                });

                // Reduce available stock
                item.Product.Stock -= item.Quantity;

                order.TotalAmount += lineTotal;
            }

            // Save order
            var createdOrder = await _orderRepository.CreateOrderAsync(order);

            // Clear customer's cart after successful order creation
            foreach (var item in cart.CartItems.ToList())
            {
                await _cartRepository.RemoveCartItemAsync(
                    cart.Id, item.ProductId);
            }

            return MapToDto(createdOrder);
        }

        // GET ALL CUSTOMER ORDERS
        public async Task<List<OrderResponseDto>> GetOrdersAsync(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

            return orders.Select(MapToDto).ToList();
        }

        // GET ORDER BY ID
        public async Task<OrderResponseDto> GetOrderByIdAsync(
            int userId, int orderId)
        {
            var order = await _orderRepository
                .GetOrderByIdAsync(orderId, userId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            return MapToDto(order);
        }

        // CANCEL ORDER
        //public async Task<bool> CancelOrderAsync(int userId, int orderId)
        //{
        //    var order = await _orderRepository
        //        .GetOrderByIdAsync(orderId, userId);

        //    if (order == null)
        //        throw new KeyNotFoundException("Order not found.");

        //    if (order.Status != OrderStatus.Pending &&
        //        order.Status != OrderStatus.Confirmed)
        //    {
        //        throw new InvalidOperationException(
        //            "This order cannot be cancelled.");
        //    }

        //    order.Status = OrderStatus.Cancelled;

        //    await _orderRepository.UpdateOrderAsync(order);

        //    return true;
        //}

        public async Task<bool> CancelOrderAsync(int userId, int orderId)
        {
            var order = await _orderRepository
                .GetOrderByIdAsync(orderId, userId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Confirmed)
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            // Restore product stock
            foreach (var item in order.OrderItems)
            {
                item.Product.Stock += item.Quantity;
            }

            // Change order status
            order.Status = OrderStatus.Cancelled;

            await _orderRepository.UpdateOrderAsync(order);

            return true;
        }

        // MAP ENTITY TO DTO
        private static OrderResponseDto MapToDto(Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                OrderDate = order.OrderDate,

                FullName = order.FullName,
                PhoneNumber = order.PhoneNumber,
                AddressLine = order.AddressLine,
                City = order.City,
                State = order.State,
                PostalCode = order.PostalCode,
                Country = order.Country,

                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        ProductImage = item.ProductImage,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.LineTotal
                    }).ToList()
            };
        }

        // MAP ENTITY TO ADMIN DTO
        private static AdminOrderResponseDto MapToAdminDto(Order order)
        {
            return new AdminOrderResponseDto
            {
                Id = order.Id,

                // Customer information
                UserId = order.UserId,
                CustomerName = order.User.FullName,
                CustomerEmail = order.User.Email,

                // Order information
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                OrderDate = order.OrderDate,

                // Delivery address
                FullName = order.FullName,
                PhoneNumber = order.PhoneNumber,
                AddressLine = order.AddressLine,
                City = order.City,
                State = order.State,
                PostalCode = order.PostalCode,
                Country = order.Country,

                // Order items
                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        ProductImage = item.ProductImage,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.LineTotal
                    }).ToList(),

                // Payment information
                Payments = order.Payments.Select(payment =>
                    new AdminPaymentResponseDto
                    {
                        Id = payment.Id,
                        Amount = payment.Amount,
                        Status = payment.Status,
                        PaymentMethod = payment.PaymentMethod,
                        RazorpayOrderId = payment.RazorpayOrderId,
                        RazorpayPaymentId = payment.RazorpayPaymentId,
                        CreatedAt = payment.CreatedAt,
                        PaidAt = payment.PaidAt
                    }).ToList()
            };
        }
        // GET ALL ORDERS FOR ADMIN
        public async Task<List<AdminOrderResponseDto>> GetAllOrdersForAdminAsync()
        {
            var orders = await _orderRepository.GetAllOrdersForAdminAsync();

            return orders.Select(MapToAdminDto).ToList();
        }

        // GET INDIVIDUAL ORDER FOR ADMIN
        public async Task<AdminOrderResponseDto?> GetOrderByIdForAdminAsync(
            int orderId)
        {
            var order = await _orderRepository
                .GetOrderByIdForAdminAsync(orderId);

            if (order == null)
            {
                return null;
            }

            return MapToAdminDto(order);
        }

       
        // SEARCH, FILTER AND PAGINATE ORDERS FOR ADMIN
        public async Task<PagedResult<AdminOrderResponseDto>>
            SearchAndFilterOrdersForAdminAsync(AdminOrderFilterDto filter)
        {
            var result = await _orderRepository
                .SearchAndFilterOrdersForAdminAsync(filter);

            return new PagedResult<AdminOrderResponseDto>
            {
                Items = result.Items
                    .Select(MapToAdminDto)
                    .ToList(),

                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }
        // UPDATE ORDER STATUS - ADMIN
        public async Task UpdateOrderStatusForAdminAsync(
            int orderId,
            UpdateOrderStatusDto dto)
        {
            // Check whether the supplied status is valid
            if (!Enum.IsDefined(typeof(OrderStatus), dto.Status))
            {
                throw new ValidationException("Invalid order status.");
            }

            // Get the order
            var order = await _orderRepository
                .GetOrderByIdForAdminAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            // Don't update if the status is already the requested status
            if (order.Status == dto.Status)
            {
                return;
            }

            // Validate the order status transition
            bool isValidTransition = order.Status switch
            {
                OrderStatus.Confirmed =>
                    dto.Status == OrderStatus.Processing,

                OrderStatus.Processing =>
                    dto.Status == OrderStatus.Shipped,

                OrderStatus.Shipped =>
                    dto.Status == OrderStatus.Delivered,

                _ => false
            };

            if (!isValidTransition)
            {
                throw new InvalidOperationException(
                    $"Order cannot be changed from {order.Status} to {dto.Status}.");
            }

            // Update order status
            order.Status = dto.Status;

            await _orderRepository.UpdateOrderAsync(order);
        }

        // CANCEL ORDER - ADMIN
        public async Task CancelOrderForAdminAsync(int orderId)
        {
            // Get order with products and payment records
            var order = await _orderRepository
                .GetOrderByIdForAdminAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            // Prevent repeated cancellation
            if (order.Status == OrderStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "This order is already cancelled.");
            }

            // Check whether payment was successful
            if (order.Payments.Any(p =>
                p.Status == PaymentStatus.Successful))
            {
                throw new InvalidOperationException(
                    "This order has a successful payment. Complete the refund process before cancelling.");
            }

            // Only Pending orders can be cancelled through this operation
            if (order.Status != OrderStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending orders can be cancelled through this operation.");
            }

            // Restore product stock
            foreach (var item in order.OrderItems)
            {
                item.Product.Stock += item.Quantity;
            }

            // Cancel pending payment attempts
            foreach (var payment in order.Payments)
            {
                if (payment.Status == PaymentStatus.Pending)
                {
                    payment.Status = PaymentStatus.Cancelled;
                }
            }

            // Update order status
            order.Status = OrderStatus.Cancelled;

            // Save all changes
            await _orderRepository.UpdateOrderAsync(order);
        }
    }
}
