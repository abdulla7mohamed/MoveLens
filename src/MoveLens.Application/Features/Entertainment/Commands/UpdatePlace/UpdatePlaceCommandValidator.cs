using FluentValidation;

namespace MoveLens.Application.Features.Entertainment.Commands.UpdatePlace;

public sealed class UpdatePlaceCommandValidator : AbstractValidator<UpdatePlaceCommand>
{
    public UpdatePlaceCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Place name is required.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Place description is required.");
        RuleFor(x => x.Moods).NotEmpty().WithMessage("At least one mood is required.");
        RuleFor(x => x.EntryFeeEgp).GreaterThanOrEqualTo(0).WithMessage("Entry fee cannot be negative.");
    }
}
