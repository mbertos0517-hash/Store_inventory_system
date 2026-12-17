using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.BLL.Services
{
    public interface IAuthService
    {
        User? Authenticate(string username, string password);
    }
}
