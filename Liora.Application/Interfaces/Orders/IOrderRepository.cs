using OrderEntity = Liora.Domain.Entities.Order;

namespace Liora.Application.Interfaces.Orders
{
    public interface IOrderRepository
    {
        Task<OrderEntity> CreateOrderAsync(OrderEntity order);

        Task<List<OrderEntity>> GetOrdersByUserIdAsync(int userId);

        Task<OrderEntity?> GetOrderByIdAsync(int orderId, int userId);
        Task UpdateOrderAsync(OrderEntity order);
    }
}
