namespace Authentication_System.Models
{
    public class UserLogin
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; } // เก็บแบบเข้ารหัสเท่านั้น
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
