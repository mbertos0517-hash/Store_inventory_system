namespace Store_inventory_system.DLL.Models
{
    /// <summary>
    /// Why a product's stock quantity changed.
    /// </summary>
    public enum StockTransactionType
    {
        /// <summary>New stock arrived from a supplier (also used for a product's opening stock).</summary>
        Restock,

        /// <summary>Stock left the store because it was sold.</summary>
        Sale,

        /// <summary>Manual correction, e.g. after a stock count, damage or loss. Can add or remove stock.</summary>
        Adjustment,

        /// <summary>A customer returned items, so stock went back up.</summary>
        Return
    }
}
