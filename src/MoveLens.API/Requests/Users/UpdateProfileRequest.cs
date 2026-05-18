namespace MoveLens.API.Requests.Users
{
    public sealed record UpdateProfileRequest(
        string? FullName,
        string? Email,
        string? CurrentPassword,
        string? NewPassword);
}
