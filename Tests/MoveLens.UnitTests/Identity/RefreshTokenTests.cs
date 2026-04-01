using MoveLens.Domain.Identity;
using Xunit;

namespace MoveLens.Domain.UnitTests.Identity;

public class RefreshTokenTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccessResult()
    {
        var id = Guid.NewGuid();
        var token = "abc-123";
        var userId = "user-123";
        var expiry = DateTimeOffset.UtcNow.AddDays(7);

        var result = RefreshToken.Create(id, token, userId, expiry);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.Id);
        Assert.Equal(token, result.Value.Token);
        Assert.Equal(userId, result.Value.UserId);
        Assert.Equal(expiry, result.Value.ExpiresOnUtc);
    }

    [Fact]
    public void Create_WithEmptyId_ReturnsError()
    {
        var result = RefreshToken.Create(Guid.Empty, "token", "userId", DateTimeOffset.UtcNow.AddDays(7));

        Assert.False(result.IsSuccess);
        Assert.Equal("RefreshToken_Id_Required", result.TopError.Code);
    }

    [Fact]
    public void Create_WithEmptyToken_ReturnsError()
    {
        var result = RefreshToken.Create(Guid.NewGuid(), "", "userId", DateTimeOffset.UtcNow.AddDays(7));

        Assert.False(result.IsSuccess);
        Assert.Equal("RefreshToken_Token_Required", result.TopError.Code);
    }

    [Fact]
    public void Create_WithEmptyUserId_ReturnsError()
    {
        var result = RefreshToken.Create(Guid.NewGuid(), "token", "", DateTimeOffset.UtcNow.AddDays(7));

        Assert.False(result.IsSuccess);
        Assert.Equal("RefreshToken_UserId_Required", result.TopError.Code);
    }

    [Fact]
    public void Create_WithPastExpiry_ReturnsError()
    {
        var result = RefreshToken.Create(Guid.NewGuid(), "token", "userId", DateTimeOffset.UtcNow.AddDays(-1));

        Assert.False(result.IsSuccess);
        Assert.Equal("RefreshToken_Expiry_Invalid", result.TopError.Code);
    }
}
