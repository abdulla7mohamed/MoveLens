using MoveLens.Api;
using MoveLens.API.Middlewares;
using MoveLens.Application;
using MoveLens.Infrastructure;
using MoveLens.Infrastructure.Persistence.Data.Initializer;
using Serilog;

DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, Configuration) =>
{
    Configuration
    .ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddTransient<GlobalExceptionMiddleware>();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();


var app = builder.Build();

await app.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MoveLens API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();

app.Run();

