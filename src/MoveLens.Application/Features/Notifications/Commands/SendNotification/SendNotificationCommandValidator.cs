using FluentValidation;

// ══════════════════════════════════════════════════════════════════════════════
// POST /api/admin/notifications/send  (Admin — broadcast or single user)
// ══════════════════════════════════════════════════════════════════════════════

namespace MoveLens.Application.Features.Notifications.Commands.SendNotification;

public sealed class SendNotificationCommandValidator
    : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(500);
    }
}
