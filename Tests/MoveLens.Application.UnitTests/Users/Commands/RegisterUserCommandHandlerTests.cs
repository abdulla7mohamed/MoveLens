using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Application.Features.Users.Commands.Register;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using Microsoft.Extensions.Logging.Abstractions;
using AutoMapper;
using NSubstitute;
using Xunit;
using User = MoveLens.Domain.Users.Entities.User;
using MoveLens.Domain.Users.ValueObjects;

using MoveLens.Application.Features.Identity.Dtos;

namespace MoveLens.Application.UnitTests.Users.Commands;

public class RegisterUserCommandHandlerTests
{
    private readonly IIdentityService _identityServiceMock;
    private readonly IUserRepository _userRepositoryMock;
    private readonly IAppDbContext _contextMock;
    private readonly IMapper _mapperMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _identityServiceMock = Substitute.For<IIdentityService>();
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _contextMock = Substitute.For<IAppDbContext>();
        _mapperMock = Substitute.For<IMapper>();

        _handler = new RegisterUserCommandHandler(
            _identityServiceMock,
            _userRepositoryMock,
            _contextMock,
            _mapperMock,
            NullLogger<RegisterUserCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessResult()
    {
        // Arrange
        var command = new RegisterUserCommand("test@test.com", "password", "John Doe");
        var authModel = new AppUserDto("identity-123", "test@test.com", new List<string>(), new List<System.Security.Claims.Claim>());
        
        _identityServiceMock.CreateAsync(command.Email, command.Password, Arg.Any<CancellationToken>())
            .Returns(authModel);

        var dto = new RegisterUserResponse(Guid.NewGuid(), "John Doe", "identity-123", true);
        _mapperMock.Map<RegisterUserResponse>(Arg.Any<User>()).Returns(dto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(dto, result.Value);
        await _userRepositoryMock.Received(1).AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenIdentityFails_ReturnsErrorResult()
    {
        // Arrange
        var command = new RegisterUserCommand("test@test.com", "password", "John Doe");
        var identityError = (Result<AppUserDto>)Error.Failure("Identity.Failed", "Failed");
        
        _identityServiceMock.CreateAsync(command.Email, command.Password, Arg.Any<CancellationToken>())
            .Returns(identityError);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Identity.Failed", result.TopError.Code);
    }
}
