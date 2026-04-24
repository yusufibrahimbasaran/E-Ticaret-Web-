namespace eticaretsitesi.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsMain { get; set; }
        // Navigation property
        public Product? Product { get; set; }
    }
}