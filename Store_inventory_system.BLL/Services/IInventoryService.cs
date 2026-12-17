using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.BLL.Services
{
    public interface IInventoryService
    {
        IReadOnlyList<Product> GetAllProducts();
        Product GetProduct(int id);

        Product AddProduct(
            string name,
            decimal price,
            int stockQuantity,
            int reorderLevel = 10,
            int? categoryId = null,
            int? supplierId = null,
            DateTime? expiryDate = null);

        Product UpdateProduct(
            int id,
            string newName,
            decimal newPrice,
            int? categoryId = null,
            int? supplierId = null,
            DateTime? expiryDate = null);

        Product DeleteProduct(int id);

        /// <summary>Adds stock. The type says why: Restock (default), Return or Adjustment.</summary>
        Product StockIn(int id, int quantity, StockTransactionType type = StockTransactionType.Restock);

        /// <summary>Removes stock. The type says why: Sale (default) or Adjustment.</summary>
        Product StockOut(int id, int quantity, StockTransactionType type = StockTransactionType.Sale);

        IReadOnlyList<Product> GetLowStockProducts();

        IReadOnlyList<Product> GetProductsByCategory(int categoryId);
        IReadOnlyList<Product> GetProductsBySupplier(int supplierId);

        /// <summary>Products whose ExpiryDate falls 7 to 30 days from today (inclusive), soonest first.</summary>
        IReadOnlyList<Product> GetProductsExpiringSoon();

        IReadOnlyList<Category> GetAllCategories();
        Category GetCategory(int id);
        Category AddCategory(string name);
        Category UpdateCategory(int id, string newName);
        Category DeleteCategory(int id);

        IReadOnlyList<Supplier> GetAllSuppliers();
        Supplier GetSupplier(int id);
        Supplier AddSupplier(string name, string contactInfo);
        Supplier UpdateSupplier(int id, string newName, string contactInfo);
        Supplier DeleteSupplier(int id);

        /// <summary>Stock movement log, newest first. Pass a productId to see one product only.</summary>
        IReadOnlyList<StockTransaction> GetStockTransactions(int? productId = null, int? limit = null);

        InventoryValuationSummary GetInventorySummary();

        void ExportProductsToCsv(string filePath, bool lowStockOnly = false);
        void ExportStockHistoryToCsv(string filePath, int? productId = null);

        void SaveChanges();
    }
}
