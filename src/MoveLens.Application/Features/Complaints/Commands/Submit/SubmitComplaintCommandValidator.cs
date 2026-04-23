using FluentValidation;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;


public sealed class SubmitComplaintCommandValidator
    : AbstractValidator<SubmitComplaintCommand>
{
    public SubmitComplaintCommandValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid complaint type.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters.")
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");
    }
}
