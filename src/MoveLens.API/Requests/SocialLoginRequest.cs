using MoveLens.Domain.Identity;

namespace MoveLens.API.Requests
{
    public sealed record SocialLoginRequest(string IdToken, SocialProvider Provider);
}
