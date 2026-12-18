using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.BLL.Services
{
    public interface IAuthService
    {
        User? CurrentUser { get; }
        bool IsAdmin { get; }

        User? Authenticate(string username, string password);
        IReadOnlyList<User> GetAllUsers();
        User CreateUser(string username, string password, UserRole role);
        void UpdateUserRole(int userId, UserRole role);
        void ResetPassword(int userId, string newPassword);
        void DeleteUser(int userId);
    }
}
