
using Microsoft.EntityFrameworkCore;
using WalletService.Models;

namespace WalletService.Data
{
    public class WalletContext: DbContext

    {

        public WalletContext(DbContextOptions<WalletContext> options): base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<WalletTransaction> WalletTransaction { get; set; }
    }
}
