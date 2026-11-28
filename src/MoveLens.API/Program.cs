using Hangfire;
using MoveLens.Api;
using MoveLens.API.Middlewares;
using MoveLens.API.Telemetry;
using MoveLens.Application;
using MoveLens.Infrastructure;
using MoveLens.Infrastructure.Persistence.Data.Initializer;
using Serilog;

DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, config) =>
    config
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.OpenTelemetry(endpoint: "http://localhost:4317"));

builder.Services.AddTransient<GlobalExceptionMiddleware>();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation()
    .AddOpenTelemetryServices(builder.Configuration);
var app = builder.Build();
await app.InitializeDatabaseAsync();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MoveLens API v1"); 
});

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire");
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.Run();