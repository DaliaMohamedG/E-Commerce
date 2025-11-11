using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Exceptions;
using Services.Abstructions.Contracts;
using Shared.DTOs.BasketDto;

namespace Services.Implementations
{
    public class BasketServices(IBasketRepository basketRepository, IMapper mapper) : IBasketService
    {
        public async Task<BasketDto?> CreateOrUpdateBasketAsync(BasketDto basket)
        {
            var CustomerBask = mapper.Map<BasketDto, CustomerBasket>(basket);
            var CreatedOrUpdated = await basketRepository.CreateOrUpdateBasketAsync(CustomerBask);
            if (CreatedOrUpdated is not null) return await GetBasketAysnc(basket.Id);
            else throw new Exception("can't update or create basket now, try again later");
        }

        public async Task<bool> DeleteBasketAsync(string key) => await basketRepository.DeleteBasketAsync(key);

        public async Task<BasketDto?> GetBasketAysnc(string key)
        {
            var basket = await basketRepository.GetBasketAsync(key);
            if (basket is not null) return mapper.Map<CustomerBasket, BasketDto>(basket);
            else throw new BasketNotFoundException(key);
        }
    }
}
