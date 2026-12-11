using Liora.Application.DTOs.Orders;
using Liora.Application.DTOs.Common;

namespace Liora.Application.Interfaces.Orders
{
    public interface IOrderService
    {
        // Customer operations
        Task<OrderResponseDto> CreateOrderAsync(
            int userId, CreateOrderDto dto);

        Task<List<OrderResponseDto>> GetOrdersAsync(int userId);

        Task<OrderResponseDto> GetOrderByIdAsync(
            int userId, int orderId);

        Task<bool> CancelOrderAsync(int userId, int orderId);

        // Admin operations
        Task<List<AdminOrderResponseDto>> GetAllOrdersForAdminAsync();

        Task<AdminOrderResponseDto?> GetOrderByIdForAdminAsync(
            int orderId);

        // Admin search, filtering and pagination
        Task<PagedResult<AdminOrderResponseDto>>
            SearchAndFilterOrdersForAdminAsync(
                AdminOrderFilterDto filter);
        Task UpdateOrderStatusForAdminAsync(
    int orderId,
    UpdateOrderStatusDto dto);
        Task CancelOrderForAdminAsync(int orderId);
    }

}