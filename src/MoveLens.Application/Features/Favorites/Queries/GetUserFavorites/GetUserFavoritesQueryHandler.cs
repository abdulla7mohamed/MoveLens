using MediatR;
using Microsoft.EntityFrameworkCore;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Favorites.Enums;

namespace MoveLens.Application.Favorites.Queries.GetUserFavorites;

public class GetUserFavoritesQueryHandler : IRequestHandler<GetUserFavoritesQuery, Result<List<FavoriteItemResponse>>>
{
    private readonly IAppDbContext _context;

    public GetUserFavoritesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<FavoriteItemResponse>>> Handle(GetUserFavoritesQuery request, CancellationToken cancellationToken)
    {
       
        var userFavorites = await _context.Favorites
            .Where(f => f.UserId == request.UserId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (!userFavorites.Any())
            return new List<FavoriteItemResponse>();

        var placeIds = userFavorites.Where(f => f.Type == FavoriteType.Place).Select(f => f.ItemId).ToList();
        var restaurantIds = userFavorites.Where(f => f.Type == FavoriteType.Restaurant).Select(f => f.ItemId).ToList();

        var resultList = new List<FavoriteItemResponse>();

        if (placeIds.Any())
        {
            var placesData = await _context.Places
                .Where(p => placeIds.Contains(p.Id) && p.IsActive)
                .Select(p => new { p.Id, p.Name, p.PhotoUrls, p.AverageRating }) 
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            
            var places = placesData.Select(p => new FavoriteItemResponse(
                p.Id,
                p.Name,
                p.PhotoUrls.FirstOrDefault(),
                p.AverageRating,
                FavoriteType.Place));

            resultList.AddRange(places);
        }

        if (restaurantIds.Any())
        {
            var restaurantsData = await _context.Restaurants
                .Where(r => restaurantIds.Contains(r.Id) && r.IsActive)
                .Select(r => new { r.Id, r.Name, r.PhotoUrls, r.AverageRating })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var restaurants = restaurantsData.Select(r => new FavoriteItemResponse(
                r.Id,
                r.Name,
                r.PhotoUrls.FirstOrDefault(),
                r.AverageRating,
                FavoriteType.Restaurant));

            resultList.AddRange(restaurants);
        }

        return resultList;
    }
}