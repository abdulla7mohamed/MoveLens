using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Station
{
    public sealed class CreateStationCommandValidator : AbstractValidator<CreateStationCommand>
    {
        public CreateStationCommandValidator()
        {
            RuleFor(x => x.GovernorateId).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Station name is required.");
        }
    }
}
