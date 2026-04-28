using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;
using OutingMood = MoveLens.Domain.Users.Enums.OutingMood;

namespace MoveLens.Domain.Entertainment.Abstractions;

public interface IPlaceRepository
{
    Task<Place?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Place>> GetByCategoryAsync(
        Guid governorateId,
        PlaceCategory? category = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<Place>> GetByMoodAsync(
        Guid governorateId,
        OutingMood mood,           
        CancellationToken ct = default);

    Task<bool> HasUserRatedAsync(
        Guid placeId, Guid userId, CancellationToken ct = default);

    Task AddAsync(Place place, CancellationToken ct = default);
    Task UpdateAsync(Place place, CancellationToken ct = default);
    Task AddRatingAsync(PlaceRating rating, CancellationToken ct = default);
}