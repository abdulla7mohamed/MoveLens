namespace MoveLens.API.Requests.Users
{
    public sealed record UpdateProfileRequest(string FullName, string Email, string PhoneNumber, string CurrentPassword, string NewPassword);
}
