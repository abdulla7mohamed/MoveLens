using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.ValueObjects;
using DomainUser = MoveLens.Domain.Users.Entities.User;

namespace MoveLens.Application.Features.Users.Commands.Register;

public sealed class RegisterUserCommandHandler(
    IIdentityService identityService,
    IAppDbContext context,
    IOtpService otpService,
    IUserRepository userRepository,
    IMapper mapper,
    ILogger<RegisterUserCommandHandler> logger)
    : IRequestHandler<RegisterUserCommand, Result<RegisterUserResponse>>
{
    public async Task<Result<RegisterUserResponse>> Handle(
        RegisterUserCommand command, CancellationToken ct)
    {
        logger.LogInformation("Registering user: {Email}", command.Email);

        var identityResult = await identityService.CreateAsync(
            command.Email, command.Password, ct);
        if (identityResult.IsError)
            return identityResult.Errors;

        var userResult = DomainUser.Create(
            command.FullName,
            identityResult.Value.UserId,
            UserPreferences.Default);
        if (userResult.IsError)
            return userResult.Errors;

        if (!string.IsNullOrWhiteSpace(command.DeviceToken))
            userResult.Value.AddDeviceToken(command.DeviceToken);


        try
        {
            await userRepository.AddAsync(userResult.Value, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "DB error for {Email}", command.Email);
            return Error.Unexpected("Database.Error", "Failed to save user.");
        }
        await context.SaveChangesAsync();

        await otpService.SendEmailConfirmationAsync(command.Email, ct);
        var response = mapper.Map<RegisterUserResponse>(userResult.Value);

        if (response is null)
            throw new Exception("MAPPER RETURNED NULL");

        return response;
    }
}