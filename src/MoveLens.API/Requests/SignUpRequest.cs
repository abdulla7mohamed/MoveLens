namespace MoveLens.API.Requests
{
    public sealed record SignUpRequest(
        string FullName,
        string Email,
        string Password,
        string ConfirmPassword);
}
