namespace ECommerceSystem.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        // Many-to-One: Order -> Customer
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Many-to-Many with Product (through OrderDetail)
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
