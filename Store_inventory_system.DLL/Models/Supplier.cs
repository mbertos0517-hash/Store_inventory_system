namespace Store_inventory_system.DLL.Models
{
    /// <summary>
    /// A supplier that provides products.
    /// </summary>
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}
