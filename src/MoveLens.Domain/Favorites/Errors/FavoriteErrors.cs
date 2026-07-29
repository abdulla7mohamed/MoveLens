using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Favorites.Errors;

public static class FavoriteErrors
{
    public static readonly Error InvalidUser = Error.Validation("Favorite.InvalidUser", "User ID cannot be empty.");
    public static readonly Error InvalidItem = Error.Validation("Favorite.InvalidItem", "Item ID cannot be empty.");
    public static readonly Error AlreadyExists = Error.Conflict("Favorite.AlreadyExists", "This item is already in your favorites.");
    public static readonly Error NotFound = Error.NotFound("Favorite.NotFound", "Favorite item not found.");
}