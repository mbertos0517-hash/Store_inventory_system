using System.Text.Json;
using System.Text.Json.Serialization;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    /// <summary>
    /// Keeps products in memory and reads/writes them to a JSON file.
    /// The stock movement log is kept beside it in "products.transactions.json" (same name as the data file).
    /// </summary>
    public class JsonProductRepository : IProductRepository
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        // Transaction types are written as text ("Sale") instead of numbers so the file is readable.
        private static readonly JsonSerializerOptions TransactionJsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly string _filePath;
        private readonly string _transactionsFilePath;
        private readonly List<Product> _products;
        private readonly List<StockTransaction> _transactions;
        private int _nextId;
        private int _nextTransactionId;
        private readonly string _categoriesFilePath;
        private readonly string _suppliersFilePath;
        private readonly List<Category> _categories;
        private readonly List<Supplier> _suppliers;
        private int _nextCategoryId;
        private int _nextSupplierId;

        public JsonProductRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.", nameof(filePath));

            _filePath = filePath;
            var basePath = Path.ChangeExtension(filePath, null);
            _transactionsFilePath = basePath + ".transactions.json";
            _categoriesFilePath = basePath + ".categories.json";
            _suppliersFilePath = basePath + ".suppliers.json";
            _products = Load();
            _transactions = LoadTransactions();
            _categories = LoadList<Category>(_categoriesFilePath);
            _suppliers = LoadList<Supplier>(_suppliersFilePath);
            _nextId = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            _nextTransactionId = _transactions.Count == 0 ? 1 : _transactions.Max(t => t.TransactionId) + 1;
            _nextCategoryId = _categories.Count == 0 ? 1 : _categories.Max(c => c.Id) + 1;
            _nextSupplierId = _suppliers.Count == 0 ? 1 : _suppliers.Max(s => s.Id) + 1;
        }

        public IReadOnlyList<Product> GetAll() => _products.Select(Clone).ToList();

        public Product? GetById(int id)
        {
            var found = _products.FirstOrDefault(p => p.Id == id);
            return found is null ? null : Clone(found);
        }

        public Product? GetByName(string name)
        {
            var found = _products.FirstOrDefault(p =>
                string.Equals(p.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));
            return found is null ? null : Clone(found);
        }

        public Product Add(Product product, StockTransaction? transaction = null)
        {
            EnsureReferencesExist(product);

            var stored = Clone(product);
            stored.Id = _nextId++;
            _products.Add(stored);

            if (transaction is not null)
                LogTransaction(transaction, stored.Id, stored.Name);

            return Clone(stored);
        }

        public void Update(Product product, StockTransaction? transaction = null)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Product with id {product.Id} was not found.");

            EnsureReferencesExist(product);
            _products[index] = Clone(product);

            if (transaction is not null)
                LogTransaction(transaction, product.Id, product.Name);
        }

        public bool Delete(int id, StockTransaction? transaction = null)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing is null)
                return false;

            _products.Remove(existing);

            if (transaction is not null)
                LogTransaction(transaction, existing.Id, existing.Name);

            return true;
        }

        public IReadOnlyList<StockTransaction> GetTransactions(int? productId = null, int? limit = null)
        {
            IEnumerable<StockTransaction> query = _transactions;
            if (productId.HasValue)
                query = query.Where(t => t.ProductId == productId.Value);

            query = query.OrderByDescending(t => t.Timestamp).ThenByDescending(t => t.TransactionId);
            if (limit.HasValue)
                query = query.Take(limit.Value);

            return query.Select(Clone).ToList();
        }

        public void Save()
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            // Write to a temp file first so a crash can't leave a half-written data file.
            var tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(_products, JsonOptions));
            File.Move(tempPath, _filePath, overwrite: true);

            var transactionsTempPath = _transactionsFilePath + ".tmp";
            File.WriteAllText(transactionsTempPath, JsonSerializer.Serialize(_transactions, TransactionJsonOptions));
            File.Move(transactionsTempPath, _transactionsFilePath, overwrite: true);

            var categoriesTempPath = _categoriesFilePath + ".tmp";
            File.WriteAllText(categoriesTempPath, JsonSerializer.Serialize(_categories, JsonOptions));
            File.Move(categoriesTempPath, _categoriesFilePath, overwrite: true);

            var suppliersTempPath = _suppliersFilePath + ".tmp";
            File.WriteAllText(suppliersTempPath, JsonSerializer.Serialize(_suppliers, JsonOptions));
            File.Move(suppliersTempPath, _suppliersFilePath, overwrite: true);
        }

        public IReadOnlyList<Product> GetProductsExpiringWithin(int days)
        {
            if (days < 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Days cannot be negative.");

            var cutoff = DateTime.Today.AddDays(days);
            return _products
                .Where(p => p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date <= cutoff)
                .OrderBy(p => p.ExpirationDate!.Value.Date)
                .ThenBy(p => p.Id)
                .Select(Clone)
                .ToList();
        }

        public IReadOnlyList<Category> GetAllCategories() =>
            _categories.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(Clone).ToList();

        public Category? GetCategoryById(int id)
        {
            var found = _categories.FirstOrDefault(c => c.Id == id);
            return found is null ? null : Clone(found);
        }

        public Category AddCategory(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);
            string name = category.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Category name is required.", nameof(category));
            if (_categories.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A category named '{name}' already exists.");

            var stored = new Category
            {
                Id = _nextCategoryId++,
                Name = name,
                Description = Clean(category.Description)
            };
            _categories.Add(stored);
            return Clone(stored);
        }

        public void UpdateCategory(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);
            string name = category.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Category name is required.", nameof(category));

            var index = _categories.FindIndex(c => c.Id == category.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Category with id {category.Id} was not found.");
            if (_categories.Any(c => c.Id != category.Id &&
                                     string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A category named '{name}' already exists.");

            _categories[index] = new Category
            {
                Id = category.Id,
                Name = name,
                Description = Clean(category.Description)
            };
        }

        // Mirrors the MySQL ON DELETE SET NULL: products stay, their CategoryId is cleared.
        public bool DeleteCategory(int id)
        {
            var existing = _categories.FirstOrDefault(c => c.Id == id);
            if (existing is null)
                return false;

            _categories.Remove(existing);
            foreach (var product in _products.Where(p => p.CategoryId == id))
                product.CategoryId = null;
            return true;
        }

        public IReadOnlyList<Supplier> GetAllSuppliers() =>
            _suppliers.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Select(Clone).ToList();

        public Supplier? GetSupplierById(int id)
        {
            var found = _suppliers.FirstOrDefault(s => s.Id == id);
            return found is null ? null : Clone(found);
        }

        public Supplier AddSupplier(Supplier supplier)
        {
            ArgumentNullException.ThrowIfNull(supplier);
            string name = supplier.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Supplier name is required.", nameof(supplier));
            if (_suppliers.Any(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A supplier named '{name}' already exists.");

            var stored = new Supplier
            {
                Id = _nextSupplierId++,
                Name = name,
                ContactName = Clean(supplier.ContactName),
                Email = Clean(supplier.Email),
                Phone = Clean(supplier.Phone),
                Address = Clean(supplier.Address)
            };
            _suppliers.Add(stored);
            return Clone(stored);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            ArgumentNullException.ThrowIfNull(supplier);
            string name = supplier.Name?.Trim() ?? string.Empty;
            if (name.Length == 0)
                throw new ArgumentException("Supplier name is required.", nameof(supplier));

            var index = _suppliers.FindIndex(s => s.Id == supplier.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Supplier with id {supplier.Id} was not found.");
            if (_suppliers.Any(s => s.Id != supplier.Id &&
                                    string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A supplier named '{name}' already exists.");

            _suppliers[index] = new Supplier
            {
                Id = supplier.Id,
                Name = name,
                ContactName = Clean(supplier.ContactName),
                Email = Clean(supplier.Email),
                Phone = Clean(supplier.Phone),
                Address = Clean(supplier.Address)
            };
        }

        // Mirrors the MySQL ON DELETE SET NULL: products stay, their SupplierId is cleared.
        public bool DeleteSupplier(int id)
        {
            var existing = _suppliers.FirstOrDefault(s => s.Id == id);
            if (existing is null)
                return false;

            _suppliers.Remove(existing);
            foreach (var product in _products.Where(p => p.SupplierId == id))
                product.SupplierId = null;
            return true;
        }

        private void EnsureReferencesExist(Product product)
        {
            if (product.CategoryId.HasValue && !_categories.Any(c => c.Id == product.CategoryId.Value))
                throw new KeyNotFoundException($"Category with id {product.CategoryId} was not found.");
            if (product.SupplierId.HasValue && !_suppliers.Any(s => s.Id == product.SupplierId.Value))
                throw new KeyNotFoundException($"Supplier with id {product.SupplierId} was not found.");
        }

        private static List<T> LoadList<T>(string path)
        {
            if (!File.Exists(path))
                return new List<T>();

            var json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static Category Clone(Category c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        };

        private static Supplier Clone(Supplier s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            ContactName = s.ContactName,
            Email = s.Email,
            Phone = s.Phone,
            Address = s.Address
        };

        private List<Product> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Product>();

            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Product>();

            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }

        private List<StockTransaction> LoadTransactions()
        {
            if (!File.Exists(_transactionsFilePath))
                return new List<StockTransaction>();

            var json = File.ReadAllText(_transactionsFilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<StockTransaction>();

            return JsonSerializer.Deserialize<List<StockTransaction>>(json, TransactionJsonOptions)
                   ?? new List<StockTransaction>();
        }

        private void LogTransaction(StockTransaction entry, int productId, string productName)
        {
            var stored = Clone(entry);
            stored.TransactionId = _nextTransactionId++;
            stored.ProductId = productId;
            stored.ProductName = productName;
            _transactions.Add(stored);
        }

        private static StockTransaction Clone(StockTransaction t) => new()
        {
            TransactionId = t.TransactionId,
            ProductId = t.ProductId,
            ProductName = t.ProductName,
            Type = t.Type,
            QuantityChanged = t.QuantityChanged,
            Timestamp = t.Timestamp
        };

        // Callers get copies so they can't change stored data without going through Update().
        private static Product Clone(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            ReorderLevel = p.ReorderLevel,
            CategoryId = p.CategoryId,
            SupplierId = p.SupplierId,
            ExpirationDate = p.ExpirationDate?.Date
        };
    }
}
