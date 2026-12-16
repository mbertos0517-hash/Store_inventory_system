using System.Reflection;
using MySqlConnector;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    /// <summary>
    /// Stores products in a MySQL database. Every change is written to the database
    /// immediately, so Save() has nothing left to do.
    /// </summary>
    public class MySqlProductRepository : IProductRepository
    {
        private const string SelectColumns =
            "Id, Name, Price, StockQuantity, ReorderLevel, CategoryId, SupplierId, ExpirationDate";

        private readonly string _connectionString;

        /// <param name="connectionString">
        /// e.g. "Server=localhost;Port=3306;Database=store_inventory;User ID=root;Password=...;"
        /// The database is created if it does not exist yet.
        /// </param>
        public MySqlProductRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));

            _connectionString = connectionString;
            EnsureDatabaseAndSchema();
        }

        public IReadOnlyList<Product> GetAll()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Products ORDER BY Id;";

            var products = new List<Product>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                products.Add(Map(reader));
            return products;
        }

        public Product? GetById(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Products WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public Product? GetByName(string name)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            // The table uses a case-insensitive collation, so this ignores letter case.
            command.CommandText = $"SELECT {SelectColumns} FROM Products WHERE Name = @name;";
            command.Parameters.AddWithValue("@name", name?.Trim() ?? string.Empty);

            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public Product Add(Product product, StockTransaction? transaction = null)
        {
            using var connection = Open();
            using var dbTransaction = connection.BeginTransaction();

            using var command = connection.CreateCommand();
            command.Transaction = dbTransaction;
            command.CommandText =
                "INSERT INTO Products (Name, Price, StockQuantity, ReorderLevel, CategoryId, SupplierId, ExpirationDate) " +
                "VALUES (@name, @price, @stock, @reorder, @category, @supplier, @expiration);";
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@price", Math.Round(product.Price, 2));
            command.Parameters.AddWithValue("@stock", product.StockQuantity);
            command.Parameters.AddWithValue("@reorder", product.ReorderLevel);
            command.Parameters.AddWithValue("@category", (object?)product.CategoryId ?? DBNull.Value);
            command.Parameters.AddWithValue("@supplier", (object?)product.SupplierId ?? DBNull.Value);
            command.Parameters.AddWithValue("@expiration", (object?)product.ExpirationDate?.Date ?? DBNull.Value);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.NoReferencedRow2)
            {
                throw new KeyNotFoundException("The selected category or supplier does not exist.", ex);
            }

            var stored = new Product
            {
                Id = Convert.ToInt32(command.LastInsertedId),
                Name = product.Name,
                Price = Math.Round(product.Price, 2),
                StockQuantity = product.StockQuantity,
                ReorderLevel = product.ReorderLevel,
                CategoryId = product.CategoryId,
                SupplierId = product.SupplierId,
                ExpirationDate = product.ExpirationDate?.Date
            };

            if (transaction is not null)
                InsertTransaction(connection, dbTransaction, transaction, stored.Id, stored.Name);

            dbTransaction.Commit();
            return stored;
        }

        public void Update(Product product, StockTransaction? transaction = null)
        {
            using var connection = Open();
            using var dbTransaction = connection.BeginTransaction();

            using var command = connection.CreateCommand();
            command.Transaction = dbTransaction;
            command.CommandText =
                "UPDATE Products SET Name = @name, Price = @price, " +
                "StockQuantity = @stock, ReorderLevel = @reorder, " +
                "CategoryId = @category, SupplierId = @supplier, ExpirationDate = @expiration " +
                "WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", product.Id);
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@price", Math.Round(product.Price, 2));
            command.Parameters.AddWithValue("@stock", product.StockQuantity);
            command.Parameters.AddWithValue("@reorder", product.ReorderLevel);
            command.Parameters.AddWithValue("@category", (object?)product.CategoryId ?? DBNull.Value);
            command.Parameters.AddWithValue("@supplier", (object?)product.SupplierId ?? DBNull.Value);
            command.Parameters.AddWithValue("@expiration", (object?)product.ExpirationDate?.Date ?? DBNull.Value);

            int affected;
            try
            {
                affected = command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.NoReferencedRow2)
            {
                throw new KeyNotFoundException("The selected category or supplier does not exist.", ex);
            }

            // Note: MySqlConnector reports "rows matched" by default, so saving identical values is fine.
            if (affected == 0)
                throw new KeyNotFoundException($"Product with id {product.Id} was not found.");

            if (transaction is not null)
                InsertTransaction(connection, dbTransaction, transaction, product.Id, product.Name);

            dbTransaction.Commit();
        }

        public bool Delete(int id, StockTransaction? transaction = null)
        {
            using var connection = Open();
            using var dbTransaction = connection.BeginTransaction();

            // Read the name first so the log entry can still say which product it was about.
            string? name;
            using (var lookup = connection.CreateCommand())
            {
                lookup.Transaction = dbTransaction;
                lookup.CommandText = "SELECT Name FROM Products WHERE Id = @id;";
                lookup.Parameters.AddWithValue("@id", id);
                name = lookup.ExecuteScalar() as string;
            }

            using var command = connection.CreateCommand();
            command.Transaction = dbTransaction;
            command.CommandText = "DELETE FROM Products WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            bool deleted = command.ExecuteNonQuery() > 0;

            if (deleted && transaction is not null)
                InsertTransaction(connection, dbTransaction, transaction, id, name ?? transaction.ProductName);

            dbTransaction.Commit();
            return deleted;
        }

        public IReadOnlyList<StockTransaction> GetTransactions(int? productId = null, int? limit = null)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "SELECT TransactionId, ProductId, ProductName, `Type`, QuantityChanged, `Timestamp` " +
                "FROM stock_transactions " +
                (productId.HasValue ? "WHERE ProductId = @productId " : string.Empty) +
                "ORDER BY `Timestamp` DESC, TransactionId DESC" +
                (limit.HasValue ? " LIMIT @limit;" : ";");

            if (productId.HasValue)
                command.Parameters.AddWithValue("@productId", productId.Value);
            if (limit.HasValue)
                command.Parameters.AddWithValue("@limit", limit.Value);

            var transactions = new List<StockTransaction>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transactions.Add(new StockTransaction
                {
                    TransactionId = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Type = Enum.Parse<StockTransactionType>(reader.GetString(3)),
                    QuantityChanged = reader.GetInt32(4),
                    // Stored as UTC; MySQL hands back an "unspecified" DateTime, so mark it as UTC.
                    Timestamp = DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc)
                });
            }
            return transactions;
        }

        public IReadOnlyList<Product> GetProductsExpiringWithin(int days)
        {
            if (days < 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Days cannot be negative.");

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                $"SELECT {SelectColumns} FROM Products " +
                "WHERE ExpirationDate IS NOT NULL AND ExpirationDate <= @cutoff " +
                "ORDER BY ExpirationDate, Id;";
            command.Parameters.AddWithValue("@cutoff", DateTime.Today.AddDays(days));

            var products = new List<Product>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                products.Add(Map(reader));
            return products;
        }

        public IReadOnlyList<Category> GetAllCategories()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Description FROM Categories ORDER BY Name;";

            var categories = new List<Category>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                categories.Add(MapCategory(reader));
            return categories;
        }

        public Category? GetCategoryById(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Description FROM Categories WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapCategory(reader) : null;
        }

        public Category AddCategory(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);
            string name = category.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Category name is required.", nameof(category));

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Categories (Name, Description) VALUES (@name, @description);";
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@description", ToDb(category.Description));

            try
            {
                command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                throw new InvalidOperationException($"A category named '{name}' already exists.", ex);
            }

            return new Category
            {
                Id = Convert.ToInt32(command.LastInsertedId),
                Name = name,
                Description = category.Description?.Trim() is { Length: > 0 } d ? d : null
            };
        }

        public void UpdateCategory(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);
            string name = category.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Category name is required.", nameof(category));

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Categories SET Name = @name, Description = @description WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", category.Id);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@description", ToDb(category.Description));

            int affected;
            try
            {
                affected = command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                throw new InvalidOperationException($"A category named '{name}' already exists.", ex);
            }

            if (affected == 0)
                throw new KeyNotFoundException($"Category with id {category.Id} was not found.");
        }

        // Products keep existing; FK_Products_Categories sets their CategoryId to NULL.
        public bool DeleteCategory(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Categories WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public IReadOnlyList<Supplier> GetAllSuppliers()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, ContactName, Email, Phone, Address FROM Suppliers ORDER BY Name;";

            var suppliers = new List<Supplier>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                suppliers.Add(MapSupplier(reader));
            return suppliers;
        }

        public Supplier? GetSupplierById(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, ContactName, Email, Phone, Address FROM Suppliers WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapSupplier(reader) : null;
        }

        public Supplier AddSupplier(Supplier supplier)
        {
            ArgumentNullException.ThrowIfNull(supplier);
            string name = supplier.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Supplier name is required.", nameof(supplier));

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT INTO Suppliers (Name, ContactName, Email, Phone, Address) " +
                "VALUES (@name, @contact, @email, @phone, @address);";
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@contact", ToDb(supplier.ContactName));
            command.Parameters.AddWithValue("@email", ToDb(supplier.Email));
            command.Parameters.AddWithValue("@phone", ToDb(supplier.Phone));
            command.Parameters.AddWithValue("@address", ToDb(supplier.Address));

            try
            {
                command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                throw new InvalidOperationException($"A supplier named '{name}' already exists.", ex);
            }

            return new Supplier
            {
                Id = Convert.ToInt32(command.LastInsertedId),
                Name = name,
                ContactName = supplier.ContactName?.Trim() is { Length: > 0 } c ? c : null,
                Email = supplier.Email?.Trim() is { Length: > 0 } e ? e : null,
                Phone = supplier.Phone?.Trim() is { Length: > 0 } p ? p : null,
                Address = supplier.Address?.Trim() is { Length: > 0 } a ? a : null
            };
        }

        public void UpdateSupplier(Supplier supplier)
        {
            ArgumentNullException.ThrowIfNull(supplier);
            string name = supplier.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Supplier name is required.", nameof(supplier));

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "UPDATE Suppliers SET Name = @name, ContactName = @contact, Email = @email, " +
                "Phone = @phone, Address = @address WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", supplier.Id);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@contact", ToDb(supplier.ContactName));
            command.Parameters.AddWithValue("@email", ToDb(supplier.Email));
            command.Parameters.AddWithValue("@phone", ToDb(supplier.Phone));
            command.Parameters.AddWithValue("@address", ToDb(supplier.Address));

            int affected;
            try
            {
                affected = command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                throw new InvalidOperationException($"A supplier named '{name}' already exists.", ex);
            }

            if (affected == 0)
                throw new KeyNotFoundException($"Supplier with id {supplier.Id} was not found.");
        }

        // Products keep existing; FK_Products_Suppliers sets their SupplierId to NULL.
        public bool DeleteSupplier(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Suppliers WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        private static object ToDb(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        private static Category MapCategory(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2)
        };

        private static Supplier MapSupplier(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            ContactName = reader.IsDBNull(2) ? null : reader.GetString(2),
            Email = reader.IsDBNull(3) ? null : reader.GetString(3),
            Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
            Address = reader.IsDBNull(5) ? null : reader.GetString(5)
        };

        // Changes are already committed by each call above.
        public void Save() { }

        private static void InsertTransaction(
            MySqlConnection connection, MySqlTransaction dbTransaction,
            StockTransaction entry, int productId, string productName)
        {
            using var command = connection.CreateCommand();
            command.Transaction = dbTransaction;
            command.CommandText =
                "INSERT INTO stock_transactions (ProductId, ProductName, `Type`, QuantityChanged, `Timestamp`) " +
                "VALUES (@productId, @productName, @type, @quantity, @timestamp);";
            command.Parameters.AddWithValue("@productId", productId);
            command.Parameters.AddWithValue("@productName", productName);
            command.Parameters.AddWithValue("@type", entry.Type.ToString());
            command.Parameters.AddWithValue("@quantity", entry.QuantityChanged);
            command.Parameters.AddWithValue("@timestamp", entry.Timestamp.ToUniversalTime());
            command.ExecuteNonQuery();
        }

        private MySqlConnection Open()
        {
            var connection = new MySqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void EnsureDatabaseAndSchema()
        {
            var builder = new MySqlConnectionStringBuilder(_connectionString);
            string database = builder.Database;
            if (string.IsNullOrWhiteSpace(database))
                throw new ArgumentException("The connection string must contain a Database name.");

            // 1) Create the database if needed (connect without selecting one).
            builder.Database = string.Empty;
            using (var serverConnection = new MySqlConnection(builder.ConnectionString))
            {
                serverConnection.Open();
                using var create = serverConnection.CreateCommand();
                create.CommandText =
                    $"CREATE DATABASE IF NOT EXISTS `{database.Replace("`", "``")}` CHARACTER SET utf8mb4;";
                create.ExecuteNonQuery();
            }

            // 2) Create the table and view if needed.
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("schema.sql")
                ?? throw new InvalidOperationException("Embedded resource 'schema.sql' was not found.");
            using var script = new StreamReader(stream);

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = script.ReadToEnd();
            command.ExecuteNonQuery();
        }

        private static Product Map(MySqlDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Price = reader.GetDecimal(2),
            StockQuantity = reader.GetInt32(3),
            ReorderLevel = reader.GetInt32(4),
            CategoryId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            SupplierId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
            ExpirationDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7).Date
        };
    }
}
