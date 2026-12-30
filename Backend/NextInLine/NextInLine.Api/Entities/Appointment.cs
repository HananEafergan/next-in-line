using NextInLine.Api.Enums;

namespace NextInLine.Api.Entities
{
    public class Appointment : BaseEntity
    {
        public required int CustomerId { get; set; }
        public required int EmployeeId { get; set; }
        public required int ServiceId { get; set; }
        public Customer? Customer { get; set; }
        public Employee? Employee { get; set; }
        public Service? Service { get; set; }
        public required DateTimeOffset StartTime { get; set; }
        public required DateTimeOffset EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public string? Notes { get; set; }
    }
}