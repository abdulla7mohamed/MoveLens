using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Complaints.Errors;

public static class ComplaintErrors
{
    public static Error InvalidUser =>
        Error.Validation("Complaint.InvalidUser", "A valid user ID is required.");

    public static Error DescriptionRequired =>
        Error.Validation("Complaint.DescriptionRequired", "Description is required.");

    public static Error DescriptionTooShort =>
        Error.Validation("Complaint.DescriptionTooShort",
            "Description must be at least 10 characters.");

    public static Error AlreadyClosed =>
        Error.Conflict("Complaint.AlreadyClosed",
            "Cannot update a complaint that is already resolved or rejected.");

    public static Error NotFound(Guid id) =>
        Error.NotFound("Complaint.NotFound", $"Complaint '{id}' was not found.");
}