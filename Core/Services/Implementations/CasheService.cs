using System.Text.Json;
using Domain.Contracts;
using Services.Abstructions.Contracts;

namespace Services.Implementations
{
    public class CasheService(ICashReposatory cashReposatory) : ICasheService
    {
        public async Task<string?> GetAsync(string casheKey) => await cashReposatory.GetAsync(casheKey);

        public async Task SetAsync(string casheKey, string value, TimeSpan timeSpan)
        {
            var val = JsonSerializer.Serialize(value);
            await cashReposatory.SetAsync(casheKey, val, timeSpan);
        }
    }
}
