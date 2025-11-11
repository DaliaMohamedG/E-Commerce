namespace Domain.Contracts
{
    public interface ICashReposatory
    {
        Task<string?> GetAsync(string cashKey);
        Task SetAsync(string cashKey, string Cashvalue, TimeSpan timeSpan);
    }
}
