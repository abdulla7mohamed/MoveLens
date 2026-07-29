using FluentValidation;

namespace MoveLens.Application.Features.Complaints.Commands.Submit;

public sealed class SubmitReportCommandValidator : AbstractValidator<SubmitReportCommand>
{
    public SubmitReportCommandValidator()
    {
        RuleFor(x => x.ViolationKey).NotEmpty();
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters.")
            .MaximumLength(1000);
        RuleFor(x => x.VehicleInfo)
            .MaximumLength(50).When(x => x.VehicleInfo is not null);
    }
}
