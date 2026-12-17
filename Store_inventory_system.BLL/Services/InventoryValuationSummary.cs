namespace Store_inventory_system.BLL.Services
{
    public class InventoryValuationSummary
    {
        public int TotalProducts { get; set; }
        public int TotalUnitsInStock { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int ExpiringSoonCount { get; set; }
    }
}
