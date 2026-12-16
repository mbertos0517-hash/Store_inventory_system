namespace Store_inventory_system.DLL.Models
{
    /// <summary>
    /// One entry in the stock movement (audit) log: what changed, by how much, why and when.
    /// </summary>
    public class StockTransaction
    {
        public int TransactionId { get; set; }

        public int ProductId { get; set; }

        /// <summary>
        /// The product's name at the time of the change. Kept so the history is still readable
        /// after the product is renamed or deleted.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        public StockTransactionType Type { get; set; }

        /// <summary>Positive when stock went up, negative when it went down.</summary>
        public int QuantityChanged { get; set; }

        /// <summary>When the change happened, in UTC (use ToLocalTime() for display).</summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
