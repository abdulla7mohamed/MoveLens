using FluentValidation;



namespace MoveLens.Application.Features.Entertainment.Queries.GetPlaces;

public sealed class GetPlacesQueryValidator : AbstractValidator<GetPlacesQuery>
{
    public GetPlacesQueryValidator()
    {
        RuleFor(x => x.GovernorateId)
            .NotEmpty().WithMessage("Governorate ID is required.");

        RuleFor(x => x.Category)
            .IsInEnum().When(x => x.Category.HasValue)
            .WithMessage("Invalid category.");
    }
}
