namespace ECommerceSystem.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        // One-to-Many: Customer -> Order
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
