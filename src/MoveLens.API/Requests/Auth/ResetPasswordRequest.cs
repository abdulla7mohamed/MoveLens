namespace MoveLens.API.Requests.Auth
{
    public sealed record ResetPasswordRequest(
        string Email,
        string Otp,
        string NewPassword,
        string ConfirmPassword);
}
