namespace eticaretsitesi.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string? Name { get; set; } // Admin / Customer
        // Navigation properties
        public ICollection<User>? Users { get; set; }
    }
}