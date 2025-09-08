namespace Domain.Entity
{
    public class UserLogin
    {
        public required string Email { get; set; }

        public required string UserName { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
