namespace NextInLine.Api.Entities
{
    public class Business : BaseEntity
    {
        public required string Name { get; set; }
        public string? LogoUrl { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public ICollection<Employee> Employees { get; set; } = [];
        public ICollection<Customer> Customers { get; set; } = [];
        public ICollection<Service> Services { get; set; } = [];
    }
}
