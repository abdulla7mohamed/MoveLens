using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
namespace MoveLens.API.Middlewares;

public sealed class GlobalExceptionMiddleware(
    ILogger<GlobalExceptionMiddleware> logger,
    IWebHostEnvironment env) : IMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Unhandled exception on {Method} {Path} | TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            var statusCode = MapException(ex);

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;

            var problem = new ProblemDetails
            {
                Title = "An error occurred while processing your request",
                Status = (int)statusCode,
                Detail = env.IsDevelopment()
                    ? ex.ToString()
                    : ex.Message,
                Instance = context.Request.Path,
                Extensions =
                {
                    ["traceId"] = context.TraceIdentifier,
                    ["exceptionType"] = ex.GetType().Name
                }
            };

            await context.Response.WriteAsJsonAsync(problem, JsonOptions);
        }
    }

    private static HttpStatusCode MapException(Exception ex)
    {
        return ex switch
        {
            KeyNotFoundException => HttpStatusCode.NotFound,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            ArgumentException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };
    }
}