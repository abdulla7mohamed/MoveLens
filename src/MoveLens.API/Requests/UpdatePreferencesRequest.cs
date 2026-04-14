using MoveLens.Domain.Users.Enums;

namespace MoveLens.API.Requests
{
    public sealed record UpdatePreferencesRequest(
        List<OutingMood> PreferredMoods,
        PreferredLanguage Language,
        decimal? MaxBudget,
        List<string> FavoriteGovernorates);
}
