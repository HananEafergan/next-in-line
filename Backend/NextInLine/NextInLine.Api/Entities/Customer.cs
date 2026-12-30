namespace NextInLine.Api.Entities
{
    public class Customer : Person
    {
        public ICollection<Appointment> Appointments { get; set; } = [];
    }
}
