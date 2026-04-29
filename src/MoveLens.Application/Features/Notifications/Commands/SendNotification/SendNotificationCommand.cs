using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Domain.Common.Results;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Notifications.Enums;
using MoveLens.Domain.Notifications.Errors;


namespace MoveLens.Application.Features.Notifications.Commands.SendNotification;

public sealed record SendNotificationCommand(
    Guid UserId,
    NotificationType Type,
    string Title,
    string Body,
    Guid? ReferenceId = null
) : IRequest<Result<Guid>>;