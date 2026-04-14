using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Identity.Commands.VerifyOtp;

public sealed record VerifyOtpCommand(string Email, string Otp) : IRequest<Result<Success>>;