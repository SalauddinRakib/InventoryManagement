using SupplyChain.Models;

namespace SupplyChain.Services.Interface
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterModel model);
        Task<string> LoginAsync(LoginModel model);
        Task<string> GetUserRoleAsync(string email);
    }
}