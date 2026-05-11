//using Hangfire;
//using MediatR;
//using MoveLens.Application.Common.Interfaces.Notifications;
//using MoveLens.Domain.Events;
//using MoveLens.Domain.Users.Abstraction;

//namespace MoveLens.Infrastructure.Services;

//public sealed class PushNotificationService
//    : INotificationHandler<UserRegisteredEvent>
//{
//    private readonly IUserRepository _users;
//    private readonly IPushNotificationService _push;
//    private readonly IBackgroundJobClient _backgroundJob;

//    public PushNotificationService(
//        IUserRepository users,
//        IPushNotificationService push,
//        IBackgroundJobClient backgroundJob)
//    {
//        _users = users;
//        _push = push;
//        _backgroundJob = backgroundJob;
//    }

//    public Task Handle(UserRegisteredEvent e, CancellationToken ct)
//    {
//        _backgroundJob.Enqueue(() => SendPush(e.UserId));
//        return Task.CompletedTask;
//    }

//    public async Task SendPush(Guid userId)
//    {
//        var user = await _users.FindByIdAsync(userId);

//        if (user is null) return;

//        foreach (var token in user.DeviceTokens)
//        {
//            await _push.SendAsync(
//                token,
//                "🎉 Welcome",
//                $"Welcome {user.FullName} IN MoveLens App ");
//        }
//    }
//}