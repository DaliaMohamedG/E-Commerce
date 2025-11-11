namespace Domain.Entities
{
    public class BaseEntity<TKey> //Generic class specify the pk type
    {
        public TKey Id { get; set; }
    }
}
