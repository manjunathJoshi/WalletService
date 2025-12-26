using WalletService.Common.RestRPC;


namespace WalletService.Services
{
    // A record to hold response data (like a Java Record or DTO)
    public record ExchangeRateResponse(string Base, Dictionary<string, decimal> Rates);

    public class CurrencyService
    {
        private readonly IHttpService _httpService;

        // Constructor Injection (Standard in .NET)
        public CurrencyService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<decimal> GetExchangeRateAsync(string currencyCode)
        {
            try
            {
                // Example call to a public API
                // Note: 'await' is like Java's CompletableFuture.join() but non-blocking
                var response = await _httpService.GetAsync<ExchangeRateResponse>("https://api.exchangerate-api.com/v4/latest/USD");

                if (response != null && response.Rates.ContainsKey(currencyCode))
                {
                    return response.Rates[currencyCode];
                }
                return 1.0m; // Default fallback
            }
            catch (Exception ex)
            {
                // Log error here
                return 1.0m;
            }
        }
    }
}