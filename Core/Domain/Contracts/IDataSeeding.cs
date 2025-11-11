namespace Domain.Contracts
{
    public interface IDataSeeding
    {
        Task IdentityDataSeed();
        Task SeedDataAsync(); //imp=>database
    }
}
