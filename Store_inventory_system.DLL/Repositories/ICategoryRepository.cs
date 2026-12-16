using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        Category? GetById(int id);
        Category? GetByName(string name);
        Category Add(Category category);
        void Update(Category category);
        bool Delete(int id);
    }
}
