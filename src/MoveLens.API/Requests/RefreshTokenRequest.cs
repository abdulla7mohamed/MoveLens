namespace MoveLens.API.Requests
{
    public sealed record RefreshTokenRequest(string RefreshToken, string ExpiredAccessToken);
}
