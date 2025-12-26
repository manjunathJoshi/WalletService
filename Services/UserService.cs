using System.Net;
using Microsoft.EntityFrameworkCore;
using WalletService.Data;
using WalletService.DTO;
using WalletService.Models;

namespace WalletService.Services
{
    public class UserService : IUserService
    {
        private readonly WalletContext _walletContext;

        public UserService(WalletContext walletContext)
        {
            _walletContext = walletContext;
        }
        async Task<StandardResponse<userCreateResponse?>> IUserService.CreateUserAsync(string name, string Email)
        {
            var standardResponse = new StandardResponse<userCreateResponse?>();
            
            try
            {

                var user = new User
                {
                    Name = name,
                    Email = Email,
                    IsActive = true
                };

                _walletContext.Users.Add(user);
                await _walletContext.SaveChangesAsync();
                standardResponse.Success = true;
                standardResponse.StatusCode = HttpStatusCode.OK;
                standardResponse.Message = "Success";
                standardResponse.Data = new userCreateResponse(UserId: user.UserId);
                return standardResponse;

            }
            catch (DbUpdateException ex)
            {
                standardResponse.Success = false;
                standardResponse.StatusCode = HttpStatusCode.Conflict;
                standardResponse.Message = ex.Message;
                standardResponse.Data = null;
                return standardResponse;
            }
            catch (Exception ex) 
            {
                standardResponse.Success = false;
                standardResponse.StatusCode = HttpStatusCode.InternalServerError;
                standardResponse.Message = ex.Message;
                standardResponse.Data = null;
                return standardResponse;
            }
        }

        async Task<List<User>> IUserService.GetAllUsersAsync()
        {
            return await _walletContext.Users.ToListAsync();
        }

        async Task<User?> IUserService.GetUserAsync(long id)
        {
            return await _walletContext.Users.FirstOrDefaultAsync(x => x.UserId == id);
        }
    }
}
