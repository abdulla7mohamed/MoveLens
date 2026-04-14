namespace MoveLens.Application.Features.Users.Dtos
{
    public sealed class LoginResponse
    {
        public string AccessToken { get; init; } = string.Empty;
        public string RefreshToken { get; init; } = string.Empty;
        public DateTime ExpiresOnUtc { get; init; }
        public UserDto User { get; init; } = default!;
    }
}
