namespace MoveLens.API.Requests.Auth
{
    public sealed record RefreshTokenRequest(string RefreshToken, string ExpiredAccessToken);
}
