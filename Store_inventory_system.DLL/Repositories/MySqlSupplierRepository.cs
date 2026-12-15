using MySqlConnector;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public class MySqlSupplierRepository : ISupplierRepository
    {
        private readonly string _connectionString;

        public MySqlSupplierRepository(string connectionString)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? throw new ArgumentException("Connection string is required.", nameof(connectionString))
                : connectionString;
        }

        public IEnumerable<Supplier> GetAll()
        {
            var items = new List<Supplier>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                "SELECT Id, Name, ContactName, Email, Phone, Address FROM Suppliers;",
                conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapSupplier(reader));
            }
            return items;
        }

        public Supplier? GetById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                "SELECT Id, Name, ContactName, Email, Phone, Address FROM Suppliers WHERE Id = @Id LIMIT 1;",
                conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapSupplier(reader);
        }

        public Supplier? GetByName(string name)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                "SELECT Id, Name, ContactName, Email, Phone, Address FROM Suppliers WHERE LOWER(Name) = LOWER(@Name) LIMIT 1;",
                conn);
            cmd.Parameters.AddWithValue("@Name", name);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapSupplier(reader);
        }

        public Supplier Add(Supplier supplier)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                @"INSERT INTO Suppliers (Name, ContactName, Email, Phone, Address)
                  VALUES (@Name, @ContactName, @Email, @Phone, @Address);
                  SELECT LAST_INSERT_ID();",
                conn);
            BindSupplierParameters(cmd, supplier, includeId: false);

            supplier.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return supplier;
        }

        public void Update(Supplier supplier)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                @"UPDATE Suppliers
                  SET Name = @Name,
                      ContactName = @ContactName,
                      Email = @Email,
                      Phone = @Phone,
                      Address = @Address
                  WHERE Id = @Id;",
                conn);
            BindSupplierParameters(cmd, supplier, includeId: true);
            cmd.ExecuteNonQuery();
        }

        public bool Delete(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("DELETE FROM Suppliers WHERE Id = @Id;", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Supplier MapSupplier(MySqlDataReader reader)
        {
            string? GetNullableString(string column) =>
                reader.IsDBNull(reader.GetOrdinal(column)) ? null : reader.GetString(column);

            return new Supplier
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                ContactName = GetNullableString("ContactName"),
                Email = GetNullableString("Email"),
                Phone = GetNullableString("Phone"),
                Address = GetNullableString("Address")
            };
        }

        private static void BindSupplierParameters(MySqlCommand cmd, Supplier supplier, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@Id", supplier.Id);

            cmd.Parameters.AddWithValue("@Name", supplier.Name);
            cmd.Parameters.AddWithValue("@ContactName", (object?)supplier.ContactName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)supplier.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)supplier.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)supplier.Address ?? DBNull.Value);
        }
    }
}
