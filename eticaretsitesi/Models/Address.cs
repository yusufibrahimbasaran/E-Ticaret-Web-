namespace eticaretsitesi.Models
{
    public class Address
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Title { get; set; } // Ev / İş
        public string? City { get; set; }
        public string? District { get; set; }
        public string? FullAddress { get; set; }
        public string? PostalCode { get; set; }
        // Navigation property
        public User? User { get; set; }
    }
}