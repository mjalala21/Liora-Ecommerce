using Liora.Application.DTOs.Orders;

namespace Liora.Application.Interfaces.Orders
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(int userId, CreateOrderDto dto);

        Task<List<OrderResponseDto>> GetOrdersAsync(int userId);

        Task<OrderResponseDto> GetOrderByIdAsync(int userId, int orderId);

        Task<bool> CancelOrderAsync(int userId, int orderId);
    }
}
