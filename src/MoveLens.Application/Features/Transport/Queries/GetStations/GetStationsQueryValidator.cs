using FluentValidation;

public sealed class GetStationsQueryValidator : AbstractValidator<GetStationsQuery>
{
    public GetStationsQueryValidator()
    {
        RuleFor(x => x.GovernorateId).NotEmpty()
            .WithMessage("Governorate ID is required.");
    }
}
