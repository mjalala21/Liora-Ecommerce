using Liora.Application.DTOs.Common;
using Liora.Application.DTOs.Orders;
using OrderEntity = Liora.Domain.Entities.Order;

namespace Liora.Application.Interfaces.Orders
{
    public interface IOrderRepository
    {
        Task<OrderEntity> CreateOrderAsync(OrderEntity order);

        Task<List<OrderEntity>> GetOrdersByUserIdAsync(int userId);

        Task<OrderEntity?> GetOrderByIdAsync(int orderId, int userId);
        Task UpdateOrderAsync(OrderEntity order);


        // Admin operations
        Task<List<OrderEntity>> GetAllOrdersForAdminAsync();

        Task<OrderEntity?> GetOrderByIdForAdminAsync(int orderId);
        Task<PagedResult<OrderEntity>> SearchAndFilterOrdersForAdminAsync(
          AdminOrderFilterDto filter);
    }
}
