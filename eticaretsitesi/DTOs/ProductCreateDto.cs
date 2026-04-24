using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace eticaretsitesi.DTOs
{
    public class ProductCreateDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        public string? ImageUrl { get; set; }

        // Görsel yükleme için (Eski modellerde bu direk olarak taşınıyordu formdan)
        public IFormFile? ImageUpload { get; set; }
        
        // Düzenleme ekranında eski resmin url'sini tutmak için
        public string? ExistingMainImageUrl { get; set; }
    }
}
