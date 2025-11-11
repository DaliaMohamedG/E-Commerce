using System.Text.Json;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using StackExchange.Redis;

namespace Persistance.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connectionMultiplexer) : IBasketRepository
    {
        private readonly IDatabase database = connectionMultiplexer.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket customerBasket, TimeSpan? timeToLive = null)
        {
            var jsonBasket = JsonSerializer.Serialize(customerBasket);
            var isCreatedOrUpdated = await database.StringSetAsync(customerBasket.Id, jsonBasket, timeToLive ?? TimeSpan.FromDays(1));
            if (isCreatedOrUpdated) return await GetBasketAsync(customerBasket.Id);
            else return null;
        }

        public async Task<bool> DeleteBasketAsync(string id) => await database.KeyDeleteAsync(id);

        public async Task<CustomerBasket?> GetBasketAsync(string key)
        {
            var basket = await database.StringGetAsync(key);
            if (basket.IsNullOrEmpty) return null;
            else return JsonSerializer.Deserialize<CustomerBasket>(basket);
        }
    }
}
