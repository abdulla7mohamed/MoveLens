using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Route.CreateTransportRoute
{
    public sealed class CreateTransportRouteCommandValidator
        : AbstractValidator<CreateTransportRouteCommand>
    {
        public CreateTransportRouteCommandValidator()
        {
            RuleFor(x => x.FromStationId).NotEmpty();
            RuleFor(x => x.ToStationId)
                .NotEmpty()
                .NotEqual(x => x.FromStationId)
                .WithMessage("Origin and destination cannot be the same.");
            RuleFor(x => x.TransportType).IsInEnum();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.DurationMinutes).GreaterThan(0);
            RuleFor(x => x.OfficialFareEgp).GreaterThanOrEqualTo(0);
        }
    }
}
