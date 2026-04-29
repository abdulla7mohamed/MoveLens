using MediatR;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Features.Notifications.Dtos;
using MoveLens.Domain.Common.Results;

namespace MoveLens.Application.Features.Notifications.Queries.GetMyNotifications;


public sealed record GetMyNotificationsQuery(bool UnreadOnly = false)
    : IRequest<Result<NotificationSummaryDto>>;
