
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.Application.Features.Users.Dtos
{

        public sealed record UpdateUserPreferencesRequest(
            List<OutingMood> PreferredMoods,
            PreferredLanguage Language,
            decimal? MaxBudget,
            List<string> FavoriteGovernorates
        );
    
}
