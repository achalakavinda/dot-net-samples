namespace JwtTokenSample.Enitities
{
    public class User
    {
        public int Id { get; set; }

        // auth fields
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // optional one-to-one to Customer
        public Customer? Customer { get; set; }

        // optional one-to-one to Lead
        public Lead? Lead { get; set; }
    }
}
