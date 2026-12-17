namespace Store_inventory_system.DLL.Models
{
    public enum UserRole
    {
        Staff,
        Admin
    }

    /// <summary>
    /// Represents an application user account for login and role-based access.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Staff;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
