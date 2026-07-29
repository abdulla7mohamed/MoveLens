using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Favorites.Enums;

namespace MoveLens.Application.Favorites.Commands.ToggleFavorite;

public record ToggleFavoriteCommand(Guid UserId, Guid ItemId, FavoriteType Type) : IRequest<Result<Success>>;
