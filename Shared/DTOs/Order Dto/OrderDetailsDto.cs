using Domain.Entities.Order_Module;

namespace Shared.DTOs.Order_Dto
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = null!;
        public DateTimeOffset OrderDate { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public OrderAddress ShippingAddress { get; set; } = null!;
        public string DeliveryMethodName { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }

}
