using Shared.DTOs.BasketDto;

namespace Services.Abstructions.Contracts
{
    public interface IBasketService
    {
        Task<BasketDto?> GetBasketAysnc(string key);
        Task<BasketDto?> CreateOrUpdateBasketAsync(BasketDto basket);
        Task<bool> DeleteBasketAsync(string key);
    }
}
