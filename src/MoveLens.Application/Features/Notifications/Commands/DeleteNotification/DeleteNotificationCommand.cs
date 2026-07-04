using MediatR;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Notifications.Commands.DeleteNotification;

public sealed record DeleteNotificationCommand(Guid Id) : IRequest<Result<Deleted>>;
