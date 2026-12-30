namespace NextInLine.Api.Entities
{
    public abstract class Person : BaseEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Email { get; set; }
        public bool IsActive { get; set; } = true;
        public Business? Business { get; set; }
        public required int BusinessId { get; set; }
    }
}