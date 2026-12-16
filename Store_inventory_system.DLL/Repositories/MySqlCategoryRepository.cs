using MySqlConnector;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public class MySqlCategoryRepository : ICategoryRepository
    {
        private readonly string _connectionString;

        public MySqlCategoryRepository(string connectionString)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? throw new ArgumentException("Connection string is required.", nameof(connectionString))
                : connectionString;
        }

        public IEnumerable<Category> GetAll()
        {
            var items = new List<Category>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("SELECT Id, Name FROM Categories;", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new Category
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name")
                });
            }
            return items;
        }

        public Category? GetById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("SELECT Id, Name FROM Categories WHERE Id = @Id LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Category
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name")
            };
        }

        public Category? GetByName(string name)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("SELECT Id, Name FROM Categories WHERE LOWER(Name) = LOWER(@Name) LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@Name", name);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Category
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name")
            };
        }

        public Category Add(Category category)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                "INSERT INTO Categories (Name) VALUES (@Name); SELECT LAST_INSERT_ID();",
                conn);
            cmd.Parameters.AddWithValue("@Name", category.Name);

            category.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return category;
        }

        public void Update(Category category)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("UPDATE Categories SET Name = @Name WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", category.Id);
            cmd.Parameters.AddWithValue("@Name", category.Name);
            cmd.ExecuteNonQuery();
        }

        public bool Delete(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("DELETE FROM Categories WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
