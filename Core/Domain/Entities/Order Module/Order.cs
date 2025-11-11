namespace Domain.Entities.Order_Module
{
    public class Order : BaseEntity<int>
    {
        public string UserEmail { get; set; } = null!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShippingAddress { get; set; } = null!;
        public int DeliveryMethodId { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal SubTotal => Items.Sum(i => i.Price * i.Quantity);
        public decimal Total => SubTotal + DeliveryMethod.Cost;
    }
}
