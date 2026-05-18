using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Users.Commands.UpdatePreferences;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Domain.Users.Enums;
using MoveLens.Domain.Users.ValueObjects;
using NSubstitute;
using Xunit;
using User = MoveLens.Domain.Users.Entities.User;

namespace MoveLens.Application.UnitTests.Users.Commands;

public class UpdateUserPreferencesCommandHandlerTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly UpdateUserPreferencesCommandHandler _handler;
    private readonly IAppDbContext _context;


    public UpdateUserPreferencesCommandHandlerTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _context = Substitute.For<IAppDbContext>();

        _handler = new UpdateUserPreferencesCommandHandler(_userRepositoryMock,_context);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessResult()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            "user-id-123",
            new List<OutingMood> { OutingMood.Calm },
            PreferredLanguage.English,
            500m,
            new List<string> { "Cairo" }
        );

        var user = User.Create("Name", "user-id-123", UserPreferences.Default).Value;

        _userRepositoryMock.FindByIdentityIdAsync(command.IdentityId, Arg.Any<CancellationToken>())
            .Returns(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(PreferredLanguage.English, user.Preferences.Language);
        Assert.Equal(500, user.Preferences.MaxBudget);
        await _userRepositoryMock.Received(1).UpdateAsync(user, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFoundError()
    {
        var command = new UpdateUserPreferencesCommand(
            "user-id-123",
            new List<OutingMood>(),
            PreferredLanguage.English,
            null,
            new List<string>()
        );

        _userRepositoryMock.FindByIdentityIdAsync(command.IdentityId, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.NotFound", result.TopError.Code);
    }
}
