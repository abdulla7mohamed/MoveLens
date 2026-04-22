using MoveLens.Domain.Users.Entities;
using MoveLens.Domain.Users.ValueObjects;
using Xunit;

namespace MoveLens.Domain.UnitTests.Users;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccessResult()
    {
        // Arrange
        var fullName = "John Doe";
        var identityId = "123-identity";
        var preferences = UserPreferences.Default;

        // Act
        var result = User.Create(fullName, identityId, preferences);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(fullName, result.Value.FullName);
        Assert.Equal(identityId, result.Value.IdentityId);
        Assert.True(result.Value.IsActive);
 
    }

    [Fact]
    public void Create_WithEmptyFullName_ReturnsError()
    {
        var result = User.Create("", "123-identity", UserPreferences.Default);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.InvalidFullName", result.TopError.Code);
    }

    [Fact]
    public void Create_WithLongFullName_ReturnsError()
    {
        var result = User.Create(new string('a', 101), "123-identity", UserPreferences.Default);

        Assert.False(result.IsSuccess);
        Assert.Equal("User.FullNameTooLong", result.TopError.Code);
    }

    [Fact]
    public void UpdateProfile_WhenActive_CompletesSuccessfully()
    {
        var user = User.Create("John", "id", UserPreferences.Default).Value;
        
        var updateResult = user.UpdateProfile("John Second");

        Assert.True(updateResult.IsSuccess);
        Assert.Equal("John Second", user.FullName);
    }
}
