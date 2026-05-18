using MediatR;
using MoveLens.Application.Features.Entertainment.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.Application.Features.Home.Queries;


public sealed record GetHomeScreenQuery(Guid GovernorateId)
    : IRequest<Result<HomeScreenDto>>;
