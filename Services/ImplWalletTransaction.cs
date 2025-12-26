using Microsoft.EntityFrameworkCore;
using WalletService.Data;
using WalletService.DTO;
using WalletService.Models;
using System.Net;

namespace WalletService.Services
{
    public class ImplWalletTransaction : IWalletTransaction
    {
        private readonly WalletContext _walletContext;
        private readonly IUserService _userService;
        private readonly CurrencyService _currencyService;

        public ImplWalletTransaction(WalletContext walletContext, IUserService userService)
        {
            _walletContext = walletContext;
            _userService = userService;
        }

        private async Task<WalletTransaction?> GetLastTransactionAsync(long userId)
        {
            return await _walletContext.WalletTransaction
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<StandardResponse<WalletTransaction?>> DepositAsync(long userId, decimal amount, string currency)
        {
            using var transaction = await _walletContext.Database.BeginTransactionAsync();
            try
            {

                var walletTxn = await GetLastTransactionAsync(userId);
                var userData = await _userService.GetUserAsync(userId);
                if (userData == null || amount <= 0) return new StandardResponse<WalletTransaction?> { Data = null, Message = "Amount cannot be less thsn zero or user undefined or no wallet transactions", StatusCode = HttpStatusCode.BadRequest, Success = false};
                decimal currentBalance = walletTxn?.ClosingBalance ?? 0;
                decimal newBalance = currentBalance + amount;
                var newRowWallet = new WalletTransaction
                {
                    ClosingBalance = newBalance,
                    User = userData,
                    UserId = userId,
                    ReferenceId = System.Guid.NewGuid().ToString()
                };
                userData.Balance = newBalance;
                await _walletContext.WalletTransaction.AddAsync(newRowWallet);
                await _walletContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return new StandardResponse<WalletTransaction?> { Data = newRowWallet, Message = "success", StatusCode = HttpStatusCode.OK, Success = true };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new StandardResponse<WalletTransaction?> { Data = null, Message = ex.Message, StatusCode = HttpStatusCode.InternalServerError, Success = true };
            }
        }
    }
}
