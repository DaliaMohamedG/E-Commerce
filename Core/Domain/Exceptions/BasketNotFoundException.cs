namespace Domain.Exceptions
{
    public sealed class BasketNotFoundException(string id) : NotFoundException($"basket with id {id} not found")
    {

    }
}
