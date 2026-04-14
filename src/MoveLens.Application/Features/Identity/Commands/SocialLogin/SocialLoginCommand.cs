using MediatR;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Identity.Commands.SocialLogin
{
    public sealed record SocialLoginCommand(
        string IdToken,
        SocialProvider Provider
    ) : IRequest<Result<LoginResponse>>;
}
