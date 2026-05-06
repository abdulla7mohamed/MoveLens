using MediatR;
using MoveLens.Application.Features.Identity;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Users.Queries.Login;

public sealed record LoginQuery(
    string Email,
    string Password,
    string? DeviceToken = null
) : IRequest<Result<LoginResponse>>;