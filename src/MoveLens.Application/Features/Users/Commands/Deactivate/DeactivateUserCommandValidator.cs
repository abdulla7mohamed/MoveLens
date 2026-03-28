using FluentValidation;

namespace MoveLens.Application.Features.Users.Commands.Deactivate;

public sealed class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.IdentityId)
            .NotEmpty().WithMessage("User id is required.");
    }
}