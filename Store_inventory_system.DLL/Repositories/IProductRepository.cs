using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    /// <summary>
    /// Contract for storing and retrieving products and their stock movement log.
    /// The BLL depends on this interface, so the storage (JSON file, SQL, ...) can be swapped.
    /// </summary>
    public interface IProductRepository
    {
        IReadOnlyList<Product> GetAll();
        Product? GetById(int id);
        Product? GetByName(string name);

        // The write methods take an optional stock transaction. When one is passed, the product
        // change and the log entry are saved together (all or nothing), so the log can never
        // disagree with the stock. The repository fills in the entry's ProductId and ProductName.
        Product Add(Product product, StockTransaction? transaction = null);
        void Update(Product product, StockTransaction? transaction = null);
        bool Delete(int id, StockTransaction? transaction = null);

        /// <summary>
        /// Products with an ExpirationDate on or before (today + days), soonest first.
        /// Already-expired products are included. Products without an expiration date are not.
        /// </summary>
        IReadOnlyList<Product> GetProductsExpiringWithin(int days);

        IReadOnlyList<Category> GetAllCategories();
        Category? GetCategoryById(int id);
        Category AddCategory(Category category);
        void UpdateCategory(Category category);
        bool DeleteCategory(int id);

        IReadOnlyList<Supplier> GetAllSuppliers();
        Supplier? GetSupplierById(int id);
        Supplier AddSupplier(Supplier supplier);
        void UpdateSupplier(Supplier supplier);
        bool DeleteSupplier(int id);

        /// <summary>
        /// Stock movement log, newest first. Pass a productId to see one product only,
        /// and a limit to cap how many entries come back.
        /// </summary>
        IReadOnlyList<StockTransaction> GetTransactions(int? productId = null, int? limit = null);

        /// <summary>Persist all pending changes ("Save and exit").</summary>
        void Save();
    }
}
