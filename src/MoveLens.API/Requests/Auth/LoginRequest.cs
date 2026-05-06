namespace MoveLens.API.Requests.Auth
{
    public sealed record LoginRequest(string Email, string Password, string DeviceToken);
}
