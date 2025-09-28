namespace JwtTokenSample.Enitities
{
    public class Lead
    {
        public int Id { get; set; }

        public string ContactName { get; set; } = string.Empty;
        public string? ContactEmail { get; set; }
        public string? Notes { get; set; }

        // optional: lead already has an app user (e.g., registered but not converted)
        public int? UserId { get; set; }
        public User? User { get; set; }

        // optional one-to-one: when converted, there will be a Customer
        public Customer? Customer { get; set; }
    }
}
