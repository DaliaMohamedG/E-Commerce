namespace Services.Abstructions.Contracts
{
    public interface ICasheService
    {
        Task<string?> GetAsync(string casheKey);
        Task SetAsync(string casheKey, string value, TimeSpan timeSpan);
    }
}
