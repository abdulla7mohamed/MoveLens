using MediatR;
using MoveLens.Application.Common.Settings;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.ResendOtp;

public sealed record ResendOtpCommand(string Email) : IRequest<Result<Success>>;