using System.Net.Http.Json;

namespace WalletService.Common.RestRPC
{
    public class ImplHttpService : IHttpService
    {
        private readonly HttpClient _httpClient;
        public ImplHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<T?> GetAsync<T>(string uri)
        {
            return await _httpClient.GetFromJsonAsync<T>(uri);
        }

        public async Task<T?> PostAsync <T> (string uri, object data)
        {
            var response = await _httpClient.PostAsJsonAsync(uri, data);

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            // Deserialize the response body
            return await response.Content.ReadFromJsonAsync<T>();
        }

    }
}
