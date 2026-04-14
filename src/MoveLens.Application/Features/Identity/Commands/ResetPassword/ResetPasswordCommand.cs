using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Otp,
    string NewPassword,
    string ConfirmPassword
) : IRequest<Result<Success>>;
