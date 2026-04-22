using FluentValidation;

namespace MoveLens.Application.Features.Transport.Queries.PlanTrip;

// ── Validator ─────────────────────────────────────────────────────────────────

public sealed class PlanTripQueryValidator : AbstractValidator<PlanTripQuery>
{
    public PlanTripQueryValidator()
    {
        RuleFor(x => x.FromStationId)
            .NotEmpty().WithMessage("Origin station is required.");

        RuleFor(x => x.ToStationId)
            .NotEmpty().WithMessage("Destination station is required.")
            .NotEqual(x => x.FromStationId)
            .WithMessage("Origin and destination cannot be the same.");

        RuleFor(x => x.Preference)
            .IsInEnum().WithMessage("Preference must be Fastest, Cheapest, or FewestTransfers.");
    }
}
