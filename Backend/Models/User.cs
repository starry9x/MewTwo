namespace Koda.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";   // Administrator, POStaff, Inventory, Planner
        public int FailedAttempts { get; set; }
        public bool IsLocked { get; set; }
        public string? ResetPin { get; set; }
        public DateTime? PinExpiry { get; set; }
    }
}
