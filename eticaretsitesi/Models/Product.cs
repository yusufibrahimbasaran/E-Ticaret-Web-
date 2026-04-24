namespace eticaretsitesi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public string? ImageUrl { get; set; }
        // Navigation properties
        public Category? Category { get; set; }
        public Brand? Brand { get; set; }
        public ICollection<ProductImage>? ProductImages { get; set; }
        public ICollection<CartItem>? CartItems { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
