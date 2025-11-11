using Domain.Entities.Order_Module;

namespace Shared.DTOs.Order_Dto
{
    public class CreateOrderDto
    {
        public string BasketId { get; set; } = null!;
        public OrderAddress ShippingAddress { get; set; } = null!;
        public int DeliveryMethodId { get; set; }
        public string CustomerEmail { get; set; } = null!;
    }

}
