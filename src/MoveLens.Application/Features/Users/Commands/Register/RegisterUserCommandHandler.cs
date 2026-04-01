using AutoMapper;
using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.ValueObjects;
using DomainUser = MoveLens.Domain.Users.Entities.User;
using Microsoft.Extensions.Logging;

namespace MoveLens.Application.Features.Users.Commands.Register;

public sealed class RegisterUserCommandHandler(
    IIdentityService identityService,
    IUserRepository userRepository,
    IAppDbContext context,  
    IMapper mapper,
    ILogger<RegisterUserCommandHandler> logger)
    : IRequestHandler<RegisterUserCommand, Result<RegisterUserResponse>>
{
    public async Task<Result<RegisterUserResponse>> Handle(
        RegisterUserCommand command,
        CancellationToken ct)
    {
        logger.LogInformation("Handling RegisterUserCommand for Email: {Email}", command.Email);

        var identityResult = await identityService.CreateAsync(command.Email, command.Password, ct);

        if (identityResult.IsError)
        {
            logger.LogError("Identity creation failed: {Errors}", identityResult.Errors);
            return identityResult.Errors;
        }

        var userResult = DomainUser.Create(
            command.FullName,
            identityResult.Value.UserId,
            UserPreferences.Default);
        logger.LogInformation("DomainUser.Create result: {Result}", userResult);

        if (userResult.IsError || userResult.Value == null)
        {
            logger.LogError("User creation failed: {Errors}", userResult.Errors);
            return userResult.Errors;
        }



        try
        {
            await userRepository.AddAsync(userResult.Value, ct);
            logger.LogInformation("User added to repository: {UserId}", userResult.Value.Id);
        }
        catch (Exception ex)
        {
            logger.LogError("Database error: {Message}", ex.Message);
            return Error.Unexpected("Database error", ex.Message);
        }

        var response = mapper.Map<RegisterUserResponse>(userResult.Value);
        logger.LogInformation("Mapper.Map input: {User}", userResult.Value);
        logger.LogInformation("Mapper.Map result: {Response}", response);

        if (response == null)
        {
            logger.LogError("Mapping failed for user: {UserId}", userResult.Value.Id);
            return Error.Unexpected("Mapping failed", "Failed to map user to RegisterUserResponse.");
        }

        logger.LogInformation("Mapping successful: {Response}", response);
        return response;
    }
}