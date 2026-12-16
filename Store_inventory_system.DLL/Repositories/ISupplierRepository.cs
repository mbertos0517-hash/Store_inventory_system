using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public interface ISupplierRepository
    {
        IEnumerable<Supplier> GetAll();
        Supplier? GetById(int id);
        Supplier? GetByName(string name);
        Supplier Add(Supplier supplier);
        void Update(Supplier supplier);
        bool Delete(int id);
    }
}
