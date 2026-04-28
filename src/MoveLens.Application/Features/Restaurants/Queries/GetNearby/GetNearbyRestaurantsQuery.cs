using FluentValidation;
using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Restaurants.Errors;


namespace MoveLens.Application.Features.Restaurants.Queries.GetNearby;

public sealed record GetNearbyRestaurantsQuery(
    Guid GovernorateId,
    double UserLat,
    double UserLng,
    double RadiusKm = 5.0
) : IRequest<Result<List<RestaurantSummaryDto>>>;





