using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Route.UpdateRouteFare
{
    public sealed class UpdateRouteFareCommandValidator : AbstractValidator<UpdateRouteFareCommand>
    {
        public UpdateRouteFareCommandValidator()
        {
            RuleFor(x => x.RouteId).NotEmpty();
            RuleFor(x => x.NewFareEgp).GreaterThanOrEqualTo(0);
        }
    }
}
