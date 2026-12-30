namespace NextInLine.Api.Entities
{
    public class Employee : Person
    {
        public ICollection<Service> Services { get; set; } = [];
        public ICollection<Appointment> Appointments { get; set; } = [];
    }
}