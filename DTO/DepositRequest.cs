namespace WalletService.DTO
{
    // "record" is great for DTOs (immutable data carriers)
    public record DepositRequest(decimal Amount, string Currency);

    // Let's add one for creating a user too
    public record CreateUserRequest(string UserName, string Email);

    public record userCreateResponse(long UserId);
}