namespace CQRS.Domain.Entities
{
    public class Category : Base
    {
        public string Name { get; set; }

        // navigation property
        public ICollection<Product> Products { get; set; }
    }
}
