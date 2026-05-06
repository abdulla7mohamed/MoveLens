using Hangfire;
using MoveLens.Api;
using MoveLens.API.Middlewares;
using MoveLens.Application;
using MoveLens.Infrastructure;
using MoveLens.Infrastructure.Persistence.Data.Initializer;
using Serilog;

DotNetEnv.Env.Load();
Console.WriteLine("STEP 1: BEFORE BUILD");
var builder = WebApplication.CreateBuilder(args);
Console.WriteLine("STEP 2: AFTER BUILDER");
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddTransient<GlobalExceptionMiddleware>();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();
Console.WriteLine("STEP 3: AFTER SERVICES");
var app = builder.Build();
Console.WriteLine("STEP 4: AFTER BUILD");
await app.InitializeDatabaseAsync();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MoveLens API v1");
    options.RoutePrefix = "swagger"; 
});

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire");
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();

app.Run();