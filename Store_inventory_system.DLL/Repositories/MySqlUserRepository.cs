using MySqlConnector;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public class MySqlUserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public MySqlUserRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public User? GetByUsername(string username)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Username, PasswordHash, Role, CreatedAt FROM Users WHERE Username = @username;";
            command.Parameters.AddWithValue("@username", username?.Trim() ?? string.Empty);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                Role = Enum.Parse<UserRole>(reader.GetString(3)),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc)
            };
        }

        public IReadOnlyList<User> GetAll()
        {
            var list = new List<User>();
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Username, PasswordHash, Role, CreatedAt FROM Users ORDER BY Username;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = Enum.Parse<UserRole>(reader.GetString(3)),
                    CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc)
                });
            }
            return list;
        }

        public User Add(User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@username, @hash, @role);";
            command.Parameters.AddWithValue("@username", user.Username.Trim());
            command.Parameters.AddWithValue("@hash", user.PasswordHash);
            command.Parameters.AddWithValue("@role", user.Role.ToString());
            command.ExecuteNonQuery();

            user.Id = Convert.ToInt32(command.LastInsertedId);
            return user;
        }

        public void UpdateRole(int userId, UserRole role)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Users SET Role = @role WHERE Id = @id;";
            command.Parameters.AddWithValue("@role", role.ToString());
            command.Parameters.AddWithValue("@id", userId);
            command.ExecuteNonQuery();
        }

        public void ResetPassword(int userId, string passwordHash)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Users SET PasswordHash = @hash WHERE Id = @id;";
            command.Parameters.AddWithValue("@hash", passwordHash);
            command.Parameters.AddWithValue("@id", userId);
            command.ExecuteNonQuery();
        }

        public void Delete(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", userId);
            command.ExecuteNonQuery();
        }
    }
}
