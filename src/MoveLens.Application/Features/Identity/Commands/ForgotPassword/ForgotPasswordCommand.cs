using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest<Result<Success>>;
