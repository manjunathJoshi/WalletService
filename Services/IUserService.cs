using WalletService.DTO;
using WalletService.Models;

namespace WalletService.Services
{
    public interface IUserService
    {
        Task<StandardResponse<userCreateResponse?>> CreateUserAsync(string userName, string Email);
        Task<User?> GetUserAsync(long id);
        Task<List<User>> GetAllUsersAsync();
    }
}
