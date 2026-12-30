namespace NextInLine.Api.Entities
{
    public class Service : BaseEntity
    {
        public required string Name { get; set; }
        public required int DurationInMinutes { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public required int BusinessId { get; set; }
        public Business? Business { get; set; }
        public ICollection<Employee> Employees { get; set; } = [];
        public ICollection<Appointment> Appointments { get; set; } = [];
    }
}