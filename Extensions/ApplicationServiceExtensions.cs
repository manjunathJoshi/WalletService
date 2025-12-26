using WalletService.Services;

namespace WalletService.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register your custom services here
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<CurrencyService>();
            services.AddScoped<IWalletTransaction, ImplWalletTransaction>();

            return services;
        }
    }
}