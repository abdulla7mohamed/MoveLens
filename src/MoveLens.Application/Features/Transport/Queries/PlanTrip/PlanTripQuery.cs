using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Transport.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Features.Transport.Queries.PlanTrip;
public sealed record PlanTripQuery(
    Guid FromStationId,
    Guid ToStationId,
    RoutePreference Preference
) : IRequest<Result<TripPlanDto>>;
