namespace MoveLens.API.Requests
{
    public sealed record VerifyOtpRequest(string Email, string Otp);
}
