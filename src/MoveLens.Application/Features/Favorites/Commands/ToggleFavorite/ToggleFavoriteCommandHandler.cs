using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Favorites.Abstraction;
using MoveLens.Domain.Favorites.Entities;

namespace MoveLens.Application.Favorites.Commands.ToggleFavorite;

public class ToggleFavoriteCommandHandler : IRequestHandler<ToggleFavoriteCommand, Result<Success>>
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IAppDbContext _context;

    public ToggleFavoriteCommandHandler(IFavoriteRepository favoriteRepository, IAppDbContext context)
    {
        _favoriteRepository = favoriteRepository;
        _context = context;
    }

    public async Task<Result<Success>> Handle(ToggleFavoriteCommand request, CancellationToken cancellationToken)
    {
        var existingFavorite = await _favoriteRepository.GetByUserAndItemAsync(
            request.UserId,
            request.ItemId,
            cancellationToken);

        if (existingFavorite is not null)
        {
            
            _favoriteRepository.Remove(existingFavorite);
        }
        else
        {
          
            var favoriteResult = Favorite.Create(request.UserId, request.ItemId, request.Type);

            if (favoriteResult.IsError)
                return favoriteResult.Errors;

            _favoriteRepository.Add(favoriteResult.Value);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}