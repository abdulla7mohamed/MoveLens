using MediatR;
using Microsoft.Extensions.Logging;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using System.Diagnostics;

namespace MoveLens.Application.Common.Behaviours;

public class PerformanceBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly ActivitySource ActivitySource =
        new("MoveLens.Application");

    private readonly ILogger<TRequest> _logger;
    private readonly IUser _user;
    private readonly IIdentityService _identityService;

    public PerformanceBehaviour(
        ILogger<TRequest> logger,
        IUser user,
        IIdentityService identityService)
    {
        _logger = logger;
        _user = user;
        _identityService = identityService;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var timer = Stopwatch.StartNew();

        TResponse response;

        using (var activity = ActivitySource.StartActivity(
            requestName,
            ActivityKind.Internal))
        {
            activity?.SetTag("mediatr.request.name", requestName);
            activity?.SetTag(
                "mediatr.request.type",
                typeof(TRequest).FullName);

            try
            {
                response = await next();
            }
            catch (Exception ex)
            {
                timer.Stop();

                activity?.SetTag(
                    "performance.elapsed_ms",
                    timer.Elapsed.TotalMilliseconds);

                activity?.SetTag("error.type", ex.GetType().FullName);
                activity?.SetStatus(ActivityStatusCode.Error);

                throw;
            }

            timer.Stop();

            activity?.SetTag(
                "performance.elapsed_ms",
                timer.Elapsed.TotalMilliseconds);
        }

        var elapsedMilliseconds = timer.ElapsedMilliseconds;

        if (elapsedMilliseconds > 500)
        {
            var userId = _user.Id ?? string.Empty;
            var userName = string.Empty;

            if (!string.IsNullOrEmpty(userId))
            {
                userName = await _identityService.GetUserNameAsync(userId);
            }

            _logger.LogWarning(
                "Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) {@UserId} {@UserName} {@Request}",
                requestName,
                elapsedMilliseconds,
                userId,
                userName,
                request);
        }

        return response;
    }
}