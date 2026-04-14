using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.VerifyOtp;

public sealed class VerifyOtpCommandHandler(IOtpService otpService)
    : IRequestHandler<VerifyOtpCommand, Result<Success>>
{
    public Task<Result<Success>> Handle(VerifyOtpCommand command, CancellationToken ct) =>
        otpService.VerifyEmailConfirmationAsync(command.Email, command.Otp, ct);
}
