using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Favorites.Enums;

namespace MoveLens.Application.Favorites.Queries.GetUserFavorites;


public record GetUserFavoritesQuery(Guid UserId) : IRequest<Result<List<FavoriteItemResponse>>>;
public record FavoriteItemResponse(
    Guid ItemId,
    string Name,
    string? PhotoUrl,
    double AverageRating,
    FavoriteType Type);