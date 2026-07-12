using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Station;

public sealed class UpdateStationCommandValidator : AbstractValidator<UpdateStationCommand>
{
    public UpdateStationCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Station name is required.");
    }
}
