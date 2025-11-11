namespace Domain.Entities.BasketModule
{
    public class CustomerBasket
    {
        public string Id { get; set; }//guid:created from client frontend
        public ICollection<BasketItem> items = [];
    }
}
