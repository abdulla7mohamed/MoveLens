using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.ResendOtp;

public sealed class ResendOtpCommandHandler(IOtpService otpService)
    : IRequestHandler<ResendOtpCommand, Result<Success>>
{
    public async Task<Result<Success>> Handle(ResendOtpCommand command, CancellationToken ct)
    {
       var resulet= await otpService.SendEmailConfirmationAsync(command.Email, ct);
        if (resulet.IsError)
            return resulet.Errors;
        else
            return Result.Success;
    }
}