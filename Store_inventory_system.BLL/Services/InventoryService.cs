using System.Text;
using Store_inventory_system.BLL.Exceptions;
using Store_inventory_system.DLL.Models;
using Store_inventory_system.DLL.Repositories;

namespace Store_inventory_system.BLL.Services
{
    /// <summary>
    /// All business rules for the store inventory live here.
    /// </summary>
    public class InventoryService : IInventoryService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISupplierRepository _supplierRepository;

        public InventoryService(
            IProductRepository repository,
            ICategoryRepository categoryRepository,
            ISupplierRepository supplierRepository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _supplierRepository = supplierRepository ?? throw new ArgumentNullException(nameof(supplierRepository));
        }

        public IReadOnlyList<Product> GetAllProducts() =>
            _repository.GetAll().OrderBy(p => p.Id).ToList();

        public Product GetProduct(int id) =>
            _repository.GetById(id) ?? throw new InventoryException($"Product with id {id} does not exist.");

        public Product AddProduct(
            string name,
            decimal price,
            int stockQuantity,
            int reorderLevel = 10,
            int? categoryId = null,
            int? supplierId = null,
            DateTime? expiryDate = null)
        {
            name = ValidateName(name);
            ValidatePrice(price);
            if (stockQuantity < 0)
                throw new InventoryException("Stock quantity cannot be negative.");
            if (reorderLevel < 0)
                throw new InventoryException("Reorder level cannot be negative.");
            if (_repository.GetByName(name) is not null)
                throw new InventoryException($"A product named '{name}' already exists.");

            if (categoryId.HasValue)
                GetCategory(categoryId.Value);
            if (supplierId.HasValue)
                GetSupplier(supplierId.Value);

            var product = new Product
            {
                Name = name,
                Price = price,
                StockQuantity = stockQuantity,
                ReorderLevel = reorderLevel,
                CategoryId = categoryId,
                SupplierId = supplierId,
                ExpirationDate = expiryDate?.Date
            };

            var openingEntry = stockQuantity > 0
                ? NewTransaction(product, StockTransactionType.Restock, stockQuantity)
                : null;

            return _repository.Add(product, openingEntry);
        }

        public Product UpdateProduct(
            int id,
            string newName,
            decimal newPrice,
            int? categoryId = null,
            int? supplierId = null,
            DateTime? expiryDate = null)
        {
            var product = GetProduct(id);
            newName = ValidateName(newName);
            ValidatePrice(newPrice);

            var sameName = _repository.GetByName(newName);
            if (sameName is not null && sameName.Id != id)
                throw new InventoryException($"A product named '{newName}' already exists.");

            if (categoryId.HasValue)
                GetCategory(categoryId.Value);
            if (supplierId.HasValue)
                GetSupplier(supplierId.Value);

            product.Name = newName;
            product.Price = newPrice;
            product.CategoryId = categoryId;
            product.SupplierId = supplierId;
            product.ExpirationDate = expiryDate?.Date;

            _repository.Update(product);
            return product;
        }

        /// <summary>Removes a product permanently and returns the product that was removed.</summary>
        public Product DeleteProduct(int id)
        {
            var product = GetProduct(id);

            var entry = product.StockQuantity > 0
                ? NewTransaction(product, StockTransactionType.Adjustment, -product.StockQuantity)
                : null;

            if (!_repository.Delete(id, entry))
                throw new InventoryException($"Product '{product.Name}' could not be deleted.");

            return product;
        }

        public Product StockIn(int id, int quantity, StockTransactionType type = StockTransactionType.Restock)
        {
            if (quantity <= 0)
                throw new InventoryException("Quantity to add must be greater than zero.");
            EnsureTypeFitsDirection(type, isIncrease: true);

            var product = GetProduct(id);
            try
            {
                product.StockQuantity = checked(product.StockQuantity + quantity);
            }
            catch (OverflowException)
            {
                throw new InventoryException("Resulting stock quantity is too large.");
            }

            _repository.Update(product, NewTransaction(product, type, quantity));
            return product;
        }

        public Product StockOut(int id, int quantity, StockTransactionType type = StockTransactionType.Sale)
        {
            if (quantity <= 0)
                throw new InventoryException("Quantity to remove must be greater than zero.");
            EnsureTypeFitsDirection(type, isIncrease: false);

            var product = GetProduct(id);
            if (quantity > product.StockQuantity)
                throw new InventoryException(
                    $"Not enough stock for '{product.Name}'. Available: {product.StockQuantity}, requested: {quantity}.");

            product.StockQuantity -= quantity;
            _repository.Update(product, NewTransaction(product, type, -quantity));
            return product;
        }

        public IReadOnlyList<Product> GetLowStockProducts() =>
            _repository.GetAll()
                       .Where(p => p.StockQuantity <= p.ReorderLevel)
                       .OrderBy(p => p.StockQuantity)
                       .ToList();

        public IReadOnlyList<Product> GetProductsByCategory(int categoryId)
        {
            GetCategory(categoryId);

            return _repository.GetAll()
                              .Where(p => p.CategoryId == categoryId)
                              .OrderBy(p => p.Id)
                              .ToList();
        }

        public IReadOnlyList<Product> GetProductsBySupplier(int supplierId)
        {
            GetSupplier(supplierId);

            return _repository.GetAll()
                              .Where(p => p.SupplierId == supplierId)
                              .OrderBy(p => p.Id)
                              .ToList();
        }

        public IReadOnlyList<Product> GetProductsExpiringSoon()
        {
            var from = DateTime.Today.AddDays(7);
            var to = DateTime.Today.AddDays(30);

            return _repository.GetAll()
                              .Where(p => p.ExpirationDate.HasValue
                                       && p.ExpirationDate.Value.Date >= from
                                       && p.ExpirationDate.Value.Date <= to)
                              .OrderBy(p => p.ExpirationDate)
                              .ToList();
        }

        public IReadOnlyList<Category> GetAllCategories() =>
            _categoryRepository.GetAll().OrderBy(c => c.Name).ToList();

        public Category GetCategory(int id) =>
            _categoryRepository.GetById(id) ?? throw new InventoryException($"Category with id {id} does not exist.");

        public Category AddCategory(string name)
        {
            name = ValidateRequired(name, "Category name");
            if (_categoryRepository.GetByName(name) is not null)
                throw new InventoryException($"A category named '{name}' already exists.");

            return _categoryRepository.Add(new Category { Name = name });
        }

        public Category UpdateCategory(int id, string newName)
        {
            var category = GetCategory(id);
            newName = ValidateRequired(newName, "Category name");

            var sameName = _categoryRepository.GetByName(newName);
            if (sameName is not null && sameName.Id != id)
                throw new InventoryException($"A category named '{newName}' already exists.");

            category.Name = newName;
            _categoryRepository.Update(category);
            return category;
        }

        public Category DeleteCategory(int id)
        {
            var category = GetCategory(id);

            if (_repository.GetAll().Any(p => p.CategoryId == id))
                throw new InventoryException($"Category '{category.Name}' still has products and can't be deleted.");

            if (!_categoryRepository.Delete(id))
                throw new InventoryException($"Category '{category.Name}' could not be deleted.");

            return category;
        }

        public IReadOnlyList<Supplier> GetAllSuppliers() =>
            _supplierRepository.GetAll().OrderBy(s => s.Name).ToList();

        public Supplier GetSupplier(int id) =>
            _supplierRepository.GetById(id) ?? throw new InventoryException($"Supplier with id {id} does not exist.");

        public Supplier AddSupplier(string name, string contactInfo)
        {
            name = ValidateRequired(name, "Supplier name");
            if (_supplierRepository.GetByName(name) is not null)
                throw new InventoryException($"A supplier named '{name}' already exists.");

            return _supplierRepository.Add(new Supplier { Name = name, ContactName = contactInfo?.Trim() });
        }

        public Supplier UpdateSupplier(int id, string newName, string contactInfo)
        {
            var supplier = GetSupplier(id);
            newName = ValidateRequired(newName, "Supplier name");

            var sameName = _supplierRepository.GetByName(newName);
            if (sameName is not null && sameName.Id != id)
                throw new InventoryException($"A supplier named '{newName}' already exists.");

            supplier.Name = newName;
            supplier.ContactName = contactInfo?.Trim();
            _supplierRepository.Update(supplier);
            return supplier;
        }

        public Supplier DeleteSupplier(int id)
        {
            var supplier = GetSupplier(id);

            if (_repository.GetAll().Any(p => p.SupplierId == id))
                throw new InventoryException($"Supplier '{supplier.Name}' still has products and can't be deleted.");

            if (!_supplierRepository.Delete(id))
                throw new InventoryException($"Supplier '{supplier.Name}' could not be deleted.");

            return supplier;
        }

        public IReadOnlyList<StockTransaction> GetStockTransactions(int? productId = null, int? limit = null)
        {
            if (limit is <= 0)
                throw new InventoryException("Limit must be greater than zero.");

            return _repository.GetTransactions(productId, limit);
        }

        public InventoryValuationSummary GetInventorySummary()
        {
            var products = GetAllProducts();
            var expiring = GetProductsExpiringSoon();

            return new InventoryValuationSummary
            {
                TotalProducts = products.Count,
                TotalUnitsInStock = products.Sum(p => p.StockQuantity),
                TotalInventoryValue = products.Sum(p => p.Price * p.StockQuantity),
                LowStockCount = products.Count(p => p.StockQuantity > 0 && p.StockQuantity <= p.ReorderLevel),
                OutOfStockCount = products.Count(p => p.StockQuantity == 0),
                ExpiringSoonCount = expiring.Count
            };
        }

        public void ExportProductsToCsv(string filePath, bool lowStockOnly = false)
        {
            var products = lowStockOnly
                ? GetLowStockProducts()
                : GetAllProducts();

            var categories = GetAllCategories().ToDictionary(c => c.Id, c => c.Name);
            var suppliers = GetAllSuppliers().ToDictionary(s => s.Id, s => s.Name);

            var sb = new StringBuilder();
            sb.AppendLine("Id,Name,Price,StockQuantity,ReorderLevel,Category,Supplier,ExpirationDate,IsLowStock");

            foreach (var p in products)
            {
                string categoryName = p.CategoryId.HasValue && categories.TryGetValue(p.CategoryId.Value, out var cName)
                    ? cName
                    : string.Empty;
                string supplierName = p.SupplierId.HasValue && suppliers.TryGetValue(p.SupplierId.Value, out var sName)
                    ? sName
                    : string.Empty;
                string expiration = p.ExpirationDate?.ToString("yyyy-MM-dd") ?? string.Empty;
                bool isLow = p.StockQuantity <= p.ReorderLevel;

                sb.AppendLine(string.Join(",",
                    p.Id,
                    EscapeCsv(p.Name),
                    p.Price.ToString("F2"),
                    p.StockQuantity,
                    p.ReorderLevel,
                    EscapeCsv(categoryName),
                    EscapeCsv(supplierName),
                    expiration,
                    isLow ? "YES" : "NO"
                ));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void ExportStockHistoryToCsv(string filePath, int? productId = null)
        {
            var transactions = GetStockTransactions(productId, limit: null);

            var sb = new StringBuilder();
            sb.AppendLine("TransactionId,ProductId,ProductName,Type,QuantityChanged,Timestamp");

            foreach (var t in transactions)
            {
                sb.AppendLine(string.Join(",",
                    t.TransactionId,
                    t.ProductId,
                    EscapeCsv(t.ProductName),
                    t.Type,
                    t.QuantityChanged,
                    t.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
                ));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        public void SaveChanges() => _repository.Save();

        private static StockTransaction NewTransaction(Product product, StockTransactionType type, int quantityChanged) =>
            new()
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Type = type,
                QuantityChanged = quantityChanged,
                Timestamp = DateTime.UtcNow
            };

        private static void EnsureTypeFitsDirection(StockTransactionType type, bool isIncrease)
        {
            if (!Enum.IsDefined(type))
                throw new InventoryException("Unknown stock transaction type.");

            if (isIncrease && type == StockTransactionType.Sale)
                throw new InventoryException("A sale removes stock, so it can't be used when adding stock.");

            if (!isIncrease && (type == StockTransactionType.Restock || type == StockTransactionType.Return))
                throw new InventoryException($"A {type.ToString().ToLowerInvariant()} adds stock, so it can't be used when removing stock.");
        }

        private static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InventoryException("Product name is required.");
            return name.Trim();
        }

        private static string ValidateRequired(string value, string label)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InventoryException($"{label} is required.");
            return value.Trim();
        }

        private static void ValidatePrice(decimal price)
        {
            if (price < 0)
                throw new InventoryException("Price cannot be negative.");
        }
    }
}
