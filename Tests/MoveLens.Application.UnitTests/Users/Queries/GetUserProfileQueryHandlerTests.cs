using MoveLens.Domain.Users.Abstraction;
using MoveLens.Application.Features.Users.Queries.GetProfile;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Domain.Common.Results;
using AutoMapper;
using NSubstitute;
using Xunit;
using User = MoveLens.Domain.Users.Entities.User;
using MoveLens.Domain.Users.ValueObjects;

namespace MoveLens.Application.UnitTests.Users.Queries;

public class GetUserProfileQueryHandlerTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly GetUserProfileQueryHandler _handler;

    public GetUserProfileQueryHandlerTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _mapperMock = Substitute.For<IMapper>();
        
        _handler = new GetUserProfileQueryHandler(_userRepositoryMock, _mapperMock);
    }

    [Fact]
    public async Task Handle_WithValidIdentityId_ReturnsProfile()
    {
        // Arrange
        var query = new GetUserProfileQuery("identity-123");
        var user = User.Create("John Doe", "identity-123", UserPreferences.Default).Value;
        
        _userRepositoryMock.FindByIdentityIdAsync(query.IdentityId, Arg.Any<CancellationToken>())
            .Returns(user);

        var dto = new UserProfileResponse(Guid.NewGuid(), "John Doe", "identity-123", true, null!);
        _mapperMock.Map<UserProfileResponse>(user).Returns(dto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(dto, result.Value);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsError()
    {
        // Arrange
        var query = new GetUserProfileQuery("identity-123");
        
        _userRepositoryMock.FindByIdentityIdAsync(query.IdentityId, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User.NotFound", result.TopError.Code);
    }
}
