using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Common.Interfaces.Services;


public interface ITripPlannerService
{
    Task<Result<TripPlanDto>> PlanTripAsync(
        Guid fromStationId,
        Guid toStationId,
        RoutePreference preference,
        CancellationToken ct = default);
}