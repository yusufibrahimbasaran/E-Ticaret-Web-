using System;

namespace eticaretsitesi.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public User? User { get; set; }
        public Product? Product { get; set; }
    }
}
