namespace Domain.Exceptions
{
    public sealed class UserNotFoundException(string email) : NotFoundException($"user with email{email} not found")
    {
    }
}
