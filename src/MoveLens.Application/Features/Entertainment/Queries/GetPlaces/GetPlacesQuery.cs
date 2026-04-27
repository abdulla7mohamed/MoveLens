using FluentValidation;
using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Entertainment.Errors;



namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaces;

public sealed record GetPlacesQuery(
    Guid GovernorateId,
    PlaceCategory? Category = null
) : IRequest<Result<List<PlaceSummaryDto>>>;



