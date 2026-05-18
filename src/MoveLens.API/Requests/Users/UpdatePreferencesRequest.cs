using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.API.Requests.Users
{
    public sealed record UpdatePreferencesRequest(
        List<OutingMood> PreferredMoods,
        PreferredLanguage Language,
        decimal? MaxBudget,
        List<string> FavoriteGovernorates);
}
