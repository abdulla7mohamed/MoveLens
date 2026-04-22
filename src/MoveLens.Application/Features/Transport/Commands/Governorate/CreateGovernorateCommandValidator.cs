using FluentValidation;

namespace MoveLens.Application.Features.Transport.Commands.Governorate;

public sealed class CreateGovernorateCommandValidator
    : AbstractValidator<CreateGovernorateCommand>
{
    public CreateGovernorateCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Governorate name is required.");
    }
}
