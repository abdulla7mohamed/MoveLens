using MediatR;
using MoveLens.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Application.Features.Notifications.Commands.MarkAsRead
{
    public sealed record MarkAsReadCommand(Guid NotificationId) : IRequest<Result<Updated>>;

}
