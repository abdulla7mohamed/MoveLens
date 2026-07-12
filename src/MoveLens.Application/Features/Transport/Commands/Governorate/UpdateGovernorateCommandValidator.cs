using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed class UpdateGovernorateCommandValidator : AbstractValidator<UpdateGovernorateCommand>
{
    public UpdateGovernorateCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Governorate name is required.");
    }
}
