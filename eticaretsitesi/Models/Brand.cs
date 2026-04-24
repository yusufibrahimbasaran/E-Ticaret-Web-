namespace eticaretsitesi.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        // Navigation properties
        public ICollection<Product>? Products { get; set; }
    }
}