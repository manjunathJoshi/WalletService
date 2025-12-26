using System.Net;

namespace WalletService.DTO
{
    public record StandardResponse<T>
    {
        public bool Success {  get; set; }
        public string Message { get; set; } = string.Empty;

        public HttpStatusCode StatusCode { get; set; }

        public T? Data { get; set; }
    }
}
