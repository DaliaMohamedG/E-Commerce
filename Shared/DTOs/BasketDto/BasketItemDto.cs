namespace Shared.DTOs.BasketDto
{
    public class BasketItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = default!;
        public string? PictureUrl { get; set; }
        public decimal Price { get; set; }
        public int quantity { get; set; }
    }
}
