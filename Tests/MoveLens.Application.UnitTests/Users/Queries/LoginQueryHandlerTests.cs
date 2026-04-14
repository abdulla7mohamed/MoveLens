using MoveLens.Domain.Users.Abstraction;
using MoveLens.Application.Features.Users.Queries.Login;
using MoveLens.Application.Features.Identity;
using MoveLens.Domain.Common.Results;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;
using MoveLens.Domain.Users.ValueObjects;

using MoveLens.Application.Features.Identity.Dtos;
using User = MoveLens.Domain.Users.Entities.User;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Common.Interfaces.Identity;

namespace MoveLens.Application.UnitTests.Users.Queries;

public class LoginQueryHandlerTests
{
    private readonly IIdentityService _identityServiceMock;
    private readonly ITokenProvider _tokenProviderMock;
    private readonly IUserRepository _userRepositoryMock;
    private readonly LoginQueryHandler _handler;

    // Refining constructor arguments to match expected types
    public LoginQueryHandlerTests()
    {
        _identityServiceMock = Substitute.For<IIdentityService>();
        _tokenProviderMock = Substitute.For<ITokenProvider>();
        _userRepositoryMock = Substitute.For<IUserRepository>();

        _handler = new LoginQueryHandler(
            _identityServiceMock,
            Substitute.For<IOtpService>(),
            _tokenProviderMock,
            _userRepositoryMock,
            Substitute.For<ILogger<LoginQueryHandler>>());
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsTokenResponse()
    {
        // Arrange
        var query = new LoginQuery("test@example.com", "PassWord1!");
        var authModel = new AppUserDto("user-id-123", "test@example.com", new List<string>(), new List<System.Security.Claims.Claim>());

        _identityServiceMock.AuthenticateAsync(query.Email, query.Password, Arg.Any<CancellationToken>())
            .Returns(authModel);

        var user = User.Create("John Doe", "user-id-123", UserPreferences.Default).Value;

        _userRepositoryMock.FindByIdentityIdAsync("user-id-123", Arg.Any<CancellationToken>())
            .Returns(user);

        var tokenResponse = new TokenResponse("abc", "refresh-abc", DateTime.UtcNow.AddMinutes(30));
        _tokenProviderMock.GenerateJwtTokenAsync(authModel, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(MoveLens.Domain.Common.Results.Result<TokenResponse>.FromSuccess(tokenResponse)));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(tokenResponse.AccessToken, result.Value.AccessToken);
    }

    [Fact]
    public async Task Handle_WhenAuthenticationFails_ReturnsAuthError()
    {
        var query = new LoginQuery("test@example.com", "PassWord1!");
        var error = Error.Failure("Auth.Failed", "Failed");

        _identityServiceMock.AuthenticateAsync(query.Email, query.Password, Arg.Any<CancellationToken>())
            .Returns(error);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("Auth.Failed", result.TopError.Code);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFoundError()
    {
        var query = new LoginQuery("test@example.com", "PassWord1!");
        var authModel = new AppUserDto("user-id-123", "test@example.com", new List<string>(), new List<System.Security.Claims.Claim>());

        _identityServiceMock.AuthenticateAsync(query.Email, query.Password, Arg.Any<CancellationToken>())
            .Returns(authModel);

        _userRepositoryMock.FindByIdentityIdAsync("user-id-123", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.NotFound", result.TopError.Code);
    }

    [Fact]
    public async Task Handle_WhenDeactivated_ReturnsDeactivatedError()
    {
        var query = new LoginQuery("test@example.com", "PassWord1!");
        var authModel = new AppUserDto("user-id-123", "test@example.com", new List<string>(), new List<System.Security.Claims.Claim>());

        _identityServiceMock.AuthenticateAsync(query.Email, query.Password, Arg.Any<CancellationToken>())
            .Returns(authModel);

        var user = User.Create("John Doe", "user-id-123", UserPreferences.Default).Value;
        user.Deactivate();

        _userRepositoryMock.FindByIdentityIdAsync("user-id-123", Arg.Any<CancellationToken>())
            .Returns(user);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.Deactivated", result.TopError.Code);
    }

    // Adjusting test to match correct constructor signature
    [Fact]
    public async Task Handle_WhenEmailConfirmationIsRequired_ReturnsForbiddenError()
    {
        var query = new LoginQuery("test@example.com", "PassWord1!");

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("Auth.EmailNotConfirmed", result.TopError.Code);
    }
}
