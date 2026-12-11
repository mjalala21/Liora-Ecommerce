using Liora.Domain.Enums;

namespace Liora.Application.DTOs.Orders
{
    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}