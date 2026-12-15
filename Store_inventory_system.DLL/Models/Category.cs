namespace Store_inventory_system.DLL.Models
{
    /// <summary>
    /// A product category.
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
