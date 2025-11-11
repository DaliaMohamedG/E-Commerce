namespace Domain.Exceptions
{
    public sealed class UnauthorisedException(string massage = "invalid email or password") : Exception(massage)
    {
    }
}
