using System.Security.Cryptography;
using System.Text;
using Store_inventory_system.DLL.Models;
using Store_inventory_system.DLL.Repositories;

namespace Store_inventory_system.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public User? CurrentUser { get; private set; }
        public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public User? Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            var user = _userRepository.GetByUsername(username.Trim());
            if (user is null) return null;

            string hash = HashPassword(password);
            if (!string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase))
                return null;

            CurrentUser = user;
            return user;
        }

        public IReadOnlyList<User> GetAllUsers()
        {
            EnsureAdmin();
            return _userRepository.GetAll();
        }

        public User CreateUser(string username, string password, UserRole role)
        {
            EnsureAdmin();
            string trimmed = username?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
                throw new ArgumentException("Username is required.");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password is required.");
            if (_userRepository.GetByUsername(trimmed) is not null)
                throw new InvalidOperationException($"Username '{trimmed}' already exists.");

            var user = new User
            {
                Username = trimmed,
                PasswordHash = HashPassword(password),
                Role = role
            };
            return _userRepository.Add(user);
        }

        public void UpdateUserRole(int userId, UserRole role)
        {
            EnsureAdmin();
            if (CurrentUser?.Id == userId && role != UserRole.Admin)
                throw new InvalidOperationException("You cannot demote your own Admin account.");

            _userRepository.UpdateRole(userId, role);
        }

        public void ResetPassword(int userId, string newPassword)
        {
            EnsureAdmin();
            if (string.IsNullOrEmpty(newPassword))
                throw new ArgumentException("New password cannot be empty.");

            _userRepository.ResetPassword(userId, HashPassword(newPassword));
        }

        public void DeleteUser(int userId)
        {
            EnsureAdmin();
            if (CurrentUser?.Id == userId)
                throw new InvalidOperationException("You cannot delete your own account.");

            _userRepository.Delete(userId);
        }

        private void EnsureAdmin()
        {
            if (!IsAdmin)
                throw new UnauthorizedAccessException("Only Admin users can manage accounts.");
        }

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
