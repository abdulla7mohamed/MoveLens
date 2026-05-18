using FluentValidation;

namespace MoveLens.Application.Features.Users.Commands.UpdateProfile;

public sealed class UpdateUserProfileCommandValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.IdentityId)
            .NotEmpty().WithMessage("User id is required.");

        // FullName: only validate when the client actually sends it
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name cannot be empty.")
            .MinimumLength(2).WithMessage("Full name must be at least 2 characters.")
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters.")
            .When(x => x.FullName is not null);

        // Email: only validate when the client actually sends it
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email cannot be empty.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
            .When(x => x.Email is not null);

        // If NewPassword is provided → CurrentPassword is mandatory
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required when setting a new password.")
            .When(x => !string.IsNullOrWhiteSpace(x.NewPassword));

        // If CurrentPassword is provided → NewPassword is mandatory
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required when current password is provided.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters.")
            .Must((cmd, newPwd) => newPwd != cmd.CurrentPassword)
                .WithMessage("New password must be different from the current password.")
            .When(x => !string.IsNullOrWhiteSpace(x.CurrentPassword));

        // Guard: at least one field must be provided (no empty update)
        RuleFor(x => x)
            .Must(x =>
                x.FullName is not null ||
                x.Email is not null ||
                !string.IsNullOrWhiteSpace(x.NewPassword))
            .WithMessage("At least one field (FullName, Email, or NewPassword) must be provided.")
            .OverridePropertyName("Request");
    }
}
