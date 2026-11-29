namespace ECommerceSystem.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }

        // Many-to-One: Product -> Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Many-to-Many with Order (through OrderDetail)
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
