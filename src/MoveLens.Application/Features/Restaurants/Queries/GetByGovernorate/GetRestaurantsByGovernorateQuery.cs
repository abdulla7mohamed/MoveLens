using MediatR;
using MoveLens.Application.Features.Restaurants.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Errors;


namespace MoveLens.Application.Features.Restaurants.Queries.GetByGovernorate;

public sealed record GetRestaurantsByGovernorateQuery(Guid GovernorateId)
    : IRequest<Result<List<RestaurantCardDto>>>;


