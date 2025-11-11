using Domain.Contracts;
using StackExchange.Redis;

namespace Persistance.Repositories
{
    public class CasheRepository(IConnectionMultiplexer connectionMultiplexer) : ICashReposatory
    {
        readonly IDatabase database=connectionMultiplexer.GetDatabase();
        public async Task<string?> GetAsync(string cashKey)
        {
            var cashevalue = await database.StringGetAsync(cashKey);
            return cashevalue.IsNullOrEmpty?null: cashevalue.ToString();
        }

        public async Task SetAsync(string cashKey, string Cashvalue, TimeSpan timeSpan)
        {
            await database.StringSetAsync(cashKey, Cashvalue, timeSpan);
        }
    }
}
