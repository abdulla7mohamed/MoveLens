using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Route;

public sealed class UpdateRouteCommandValidator : AbstractValidator<UpdateRouteCommand>
{
    public UpdateRouteCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Route name is required.");
        RuleFor(x => x.DurationMinutes).GreaterThan(0).WithMessage("Duration must be greater than 0.");
        RuleFor(x => x.OfficialFareEgp).GreaterThanOrEqualTo(0).WithMessage("Fare cannot be negative.");
    }
}
