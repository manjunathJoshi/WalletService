using Microsoft.EntityFrameworkCore;
using WalletService.Data;

namespace WalletService.Extensions
{
    public static class DataServiceExtensions
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration config)
        {
            // The connection string is read from appsettings.json
            var connectionString = config.GetConnectionString("DefaultConnection");

            services.AddDbContext<WalletContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            return services;
        }
    }
}