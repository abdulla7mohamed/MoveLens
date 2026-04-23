using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.API.Requests.Complaints
{
    public sealed record SubmitComplaintRequest(
        Guid RouteId,
        ComplaintType Type,
        string Description);
}
