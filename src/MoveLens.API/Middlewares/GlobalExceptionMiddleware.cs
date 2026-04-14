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
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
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
                "Unhandled exception on {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

         
            var problem = new ProblemDetails
            {
                Title = "Internal Server Error",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = env.IsDevelopment()
                    ? ex.ToString()                   
                    : $"{ex.GetType().Name}: {ex.Message}", 
                Instance = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(problem, JsonOptions);
        }
    }
}