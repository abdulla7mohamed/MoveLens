using FluentValidation;

namespace MoveLens.Application.Features.Transport.Queries.HowToGo;

public sealed class HowToGoQueryValidator : AbstractValidator<HowToGoQuery>
{
    public HowToGoQueryValidator()
    {
        RuleFor(x => x.FromStationId).NotEmpty();
        RuleFor(x => x.ToStationId).NotEmpty()
            .NotEqual(x => x.FromStationId)
            .WithMessage("Origin and destination cannot be the same.");
        RuleFor(x => x.DestinationName).NotEmpty();
        RuleFor(x => x.DestinationType).NotEmpty();
    }
}
