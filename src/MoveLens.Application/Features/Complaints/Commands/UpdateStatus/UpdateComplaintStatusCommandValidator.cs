using FluentValidation;
using MoveLens.Domain.Complaints.Enums;

namespace MoveLens.Application.Features.Complaints.Commands.UpdateStatus;

public sealed class UpdateComplaintStatusCommandValidator
    : AbstractValidator<UpdateComplaintStatusCommand>
{
    public UpdateComplaintStatusCommandValidator()
    {
        RuleFor(x => x.ComplaintId).NotEmpty();

        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("Invalid complaint status.")
            .NotEqual(ComplaintStatus.Pending)
            .WithMessage("Cannot set status back to Pending.");

        RuleFor(x => x.AdminNote)
            .MaximumLength(500)
            .WithMessage("Admin note must not exceed 500 characters.");
    }
}
