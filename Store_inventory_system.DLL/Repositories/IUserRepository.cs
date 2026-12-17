using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.DLL.Repositories
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        IReadOnlyList<User> GetAll();
        User Add(User user);
    }
}
