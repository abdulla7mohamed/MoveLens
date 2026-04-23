namespace MoveLens.API.Requests.Auth
{
    public sealed record VerifyOtpRequest(string Email, string Otp);
}
