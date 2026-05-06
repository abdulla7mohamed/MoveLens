namespace MoveLens.API.Requests.Auth
{
    public sealed record SignUpRequest(
        string FullName,
        string Email,
        string Password,
        string ConfirmPassword,
        string DeviceToken);
}
