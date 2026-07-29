using MoveLens.Domain.Common;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Favorites.Enums;
using MoveLens.Domain.Favorites.Errors;

namespace MoveLens.Domain.Favorites.Entities;

public sealed class Favorite : AuditableEntity
{
    public Guid UserId { get; private set; }
    public Guid ItemId { get; private set; }
    public FavoriteType Type { get; private set; }

    private Favorite() { }

    private Favorite(Guid id, Guid userId, Guid itemId, FavoriteType type) : base(id)
    {
        UserId = userId;
        ItemId = itemId;
        Type = type;
    }

    public static Result<Favorite> Create(Guid userId, Guid itemId, FavoriteType type, Guid? id = null)
    {
        if (userId == Guid.Empty)
            return FavoriteErrors.InvalidUser;

        if (itemId == Guid.Empty)
            return FavoriteErrors.InvalidItem;

        // Optionally validate the enum type here

        return new Favorite(id ?? Guid.NewGuid(), userId, itemId, type);
    }
}