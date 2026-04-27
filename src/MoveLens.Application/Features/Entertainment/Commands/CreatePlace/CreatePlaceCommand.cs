using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Entertainment.Errors;

namespace MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

public sealed record CreatePlaceCommand(
    Guid GovernorateId,
    string Name,
    string Description,
    PlaceCategory Category,
    double Latitude,
    double Longitude,
    string? Address,
    List<OutingMood> Moods,
    List<string> PhotoUrls
) : IRequest<Result<Guid>>;



