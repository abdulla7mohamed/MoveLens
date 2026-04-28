using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Restaurants.Errors;

namespace MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;

public sealed record CreateRestaurantCommand(
    Guid GovernorateId,
    string Name,
    string Description,
    string PhoneNumber,
    double Latitude,
    double Longitude,
    string? Address,
    string? OpeningHours,
    List<string> PhotoUrls
) : IRequest<Result<Guid>>;



