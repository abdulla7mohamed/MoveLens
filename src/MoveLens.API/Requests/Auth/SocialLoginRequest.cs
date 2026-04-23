using MoveLens.Domain.Identity;

namespace MoveLens.API.Requests.Auth
{
    public sealed record SocialLoginRequest(string IdToken, SocialProvider Provider);
}
