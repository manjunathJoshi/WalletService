using Microsoft.AspNetCore.Mvc;
using WalletService.Data;
using WalletService.DTO;
using WalletService.Models;
using WalletService.Services;

namespace WalletService.Controller
{
    [ApiController]
    [Route("v1/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IWalletTransaction _walletTransaction;

        public WalletsController(IUserService userService, IWalletTransaction walletTransaction) { 
            _userService = userService;
            _walletTransaction = walletTransaction;
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("user/{id}")]
        public async Task<ActionResult<User>> GetUser(long id)
        {
            var user = await _userService.GetUserAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost("user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var user = await _userService.CreateUserAsync(request.UserName, request.Email);
            return StatusCode((int)user.StatusCode, user);
        }

        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> Deposit(long id, [FromBody] DepositRequest request)
        {
            // Controller simply delegates work
            var txn = await _walletTransaction.DepositAsync(id, request.Amount, request.Currency);
            return StatusCode((int)txn.StatusCode, txn);

        }

    }


}
