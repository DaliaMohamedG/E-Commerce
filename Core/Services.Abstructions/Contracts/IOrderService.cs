using Shared.DTOs.Order_Dto;

namespace Services.Abstructions.Contracts
{
    public interface IOrderService
    {
        Task<OrderDetailsDto> CreateOrderAsync(CreateOrderDto orderDto);

        Task<IEnumerable<OrderDetailsDto>> GetAllOrdersAsync();

        Task<OrderDetailsDto?> GetOrderByIdAsync(int id);

        Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethodsAsync();
    }
}
