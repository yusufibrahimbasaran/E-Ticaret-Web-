using eticaretsitesi.Models;

namespace eticaretsitesi.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        
        // Navigation properties as simple strings / nested mapped objects
        public string? CategoryName { get; set; }
        public string? BrandName { get; set; }
        public string? MainImageUrl { get; set; }
    }
}
