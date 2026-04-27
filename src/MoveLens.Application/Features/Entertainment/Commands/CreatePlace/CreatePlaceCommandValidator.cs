using FluentValidation;

namespace MoveLens.Application.Features.Entertainment.Commands.CreatePlace;

public sealed class CreatePlaceCommandValidator : AbstractValidator<CreatePlaceCommand>
{
    public CreatePlaceCommandValidator()
    {
        RuleFor(x => x.GovernorateId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.Moods).NotEmpty()
            .WithMessage("At least one mood is required.");
        RuleForEach(x => x.Moods).IsInEnum();
        RuleForEach(x => x.PhotoUrls).NotEmpty();
    }
}
