using Liora.Application.DTOs.Orders;
using Liora.Application.Interfaces.Orders;
using Liora.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Liora.API.Controllers.Admin
{
    [Route("api/admin/orders")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminOrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public AdminOrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 1. Get all customer orders
        [HttpGet]
        public async Task<IActionResult> GetAllOrdersAsync()
        {
            var orders = await _orderService.GetAllOrdersForAdminAsync();

            return Ok(orders);
        }

        // 2. Get individual order details
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrderByIdAsync(int orderId)
        {
            var order = await _orderService
                .GetOrderByIdForAdminAsync(orderId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            return Ok(order);
        }
            
        // Search, filter and paginate orders for Admin
        [HttpGet("search")]
        public async Task<IActionResult> SearchAndFilterOrdersAsync(
    [FromQuery] AdminOrderFilterDto filter)
        {
            // Validate page number
            if (filter.PageNumber < 1)
            {
                return BadRequest("Page number must be at least 1.");
            }

            // Validate page size
            if (filter.PageSize < 1 || filter.PageSize > 100)
            {
                return BadRequest("Page size must be between 1 and 100.");
            }

            // Validate date range
            if (filter.FromDate.HasValue &&
                filter.ToDate.HasValue &&
                filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                return BadRequest(
                    "From date cannot be later than To date.");
            }

            // Validate order status
            if (filter.Status.HasValue &&
                !Enum.IsDefined(typeof(OrderStatus), filter.Status.Value))
            {
                return BadRequest("Invalid order status.");
            }

            var orders = await _orderService
                .SearchAndFilterOrdersForAdminAsync(filter);

            return Ok(orders);
        }
        // Update order status - Admin only
        [HttpPatch("{orderId:int}/status")]
        public async Task<IActionResult> UpdateOrderStatusAsync(
            int orderId,
            [FromBody] UpdateOrderStatusDto dto)
        {
            await _orderService.UpdateOrderStatusForAdminAsync(
                orderId, dto);

            return Ok(new
            {
                message = "Order status updated successfully."
            });
        }
        // CANCEL ORDER - ADMIN
        [HttpPatch("{orderId:int}/cancel")]
        public async Task<IActionResult> CancelOrderAsync(int orderId)
        {
            try
            {
                await _orderService.CancelOrderForAdminAsync(orderId);

                return Ok(new
                {
                    message = "Order cancelled successfully."
                });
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
    }
}