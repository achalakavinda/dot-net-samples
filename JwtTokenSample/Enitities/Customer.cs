namespace JwtTokenSample.Enitities
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }

        // optional: this customer came from a lead
        public int? LeadId { get; set; }
        public Lead? Lead { get; set; }

        // optional: customer has an app user
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
