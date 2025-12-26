using WalletService.Models;
using WalletService.DTO;

namespace WalletService.Services
{
    public interface IWalletTransaction
    {

        //private Task<WalletTransaction> GetLastTransactionAsync(long userId);

        Task<StandardResponse<WalletTransaction?>> DepositAsync(long userId, decimal amount, string currency);

    }
}
