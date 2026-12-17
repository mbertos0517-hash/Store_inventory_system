using System.Security.Cryptography;
using System.Text;
using Store_inventory_system.DLL.Models;
using Store_inventory_system.DLL.Repositories;

namespace Store_inventory_system.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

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
            return string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase)
                ? user
                : null;
        }

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
