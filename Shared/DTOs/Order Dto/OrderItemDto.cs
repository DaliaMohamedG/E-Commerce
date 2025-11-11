namespace Shared.DTOs.Order_Dto
{
    public class OrderItemDto
    {
        public string ProductName { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

}
