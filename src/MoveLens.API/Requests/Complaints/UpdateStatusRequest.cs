using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.API.Requests.Complaints
{
    public sealed record UpdateStatusRequest(
        ComplaintStatus NewStatus,
        string? AdminNote);
}
