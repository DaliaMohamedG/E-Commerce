namespace Domain.Exceptions
{
    public class ProductNotFoundException(int id) : NotFoundException($"the product with id {id} not found")
    {
    }
}
