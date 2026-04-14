using MoveLens.Domain.Users.Abstraction;
using MoveLens.Application.Features.Users.Commands.UpdateProfile;
using MoveLens.Domain.Common.Results;
using NSubstitute;
using Xunit;
using User = MoveLens.Domain.Users.Entities.User;
using MoveLens.Domain.Users.ValueObjects;
using MoveLens.Application.Common.Interfaces;

namespace MoveLens.Application.UnitTests.Users.Commands;

public class UpdateUserProfileCommandHandlerTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly UpdateUserProfileCommandHandler _handler;
    private readonly IAppDbContext _context;

    public UpdateUserProfileCommandHandlerTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _context = Substitute.For<IAppDbContext>();
        _handler = new UpdateUserProfileCommandHandler(_userRepositoryMock,_context);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessResult()
    {
        // Arrange
        var command = new UpdateUserProfileCommand("user-id-123", "New Name");
        var user = User.Create("Old Name", "user-id-123", UserPreferences.Default).Value;

        _userRepositoryMock.FindByIdentityIdAsync(command.IdentityId, Arg.Any<CancellationToken>())
            .Returns(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Name", user.FullName);
        await _userRepositoryMock.Received(1).UpdateAsync(user, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFoundError()
    {
        var command = new UpdateUserProfileCommand("user-id-123", "New Name");

        _userRepositoryMock.FindByIdentityIdAsync(command.IdentityId, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.NotFound", result.TopError.Code);
    }

    [Fact]
    public async Task Handle_WhenProfileUpdateFails_ReturnsDomainError()
    {
        var command = new UpdateUserProfileCommand("user-id-123", "");
        var user = User.Create("Old Name", "user-id-123", UserPreferences.Default).Value;

        _userRepositoryMock.FindByIdentityIdAsync(command.IdentityId, Arg.Any<CancellationToken>())
            .Returns(user);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.InvalidFullName", result.TopError.Code);
    }
}
