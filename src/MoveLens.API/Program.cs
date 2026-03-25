using MoveLens.Api;
using MoveLens.API.Middlewares;
using MoveLens.Application;
using MoveLens.Infrastructure;
using MoveLens.Infrastructure.Persistence.Data.Initializer;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


ConfigureEnvironmentVariables(builder);


builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddTransient<GlobalExceptionMiddleware>();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();


var app = builder.Build();

await app.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment())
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
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();


var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");

static void ConfigureEnvironmentVariables(WebApplicationBuilder builder)
{
    // Connection String
    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
    if (!string.IsNullOrEmpty(connectionString))
    {
        builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;
    }

    // JWT Settings
    var jwtSecret = Environment.GetEnvironmentVariable("JwtSettings__Secret");
    if (!string.IsNullOrEmpty(jwtSecret))
    {
        builder.Configuration["JwtSettings:Secret"] = jwtSecret;
    }

    var jwtIssuer = Environment.GetEnvironmentVariable("JwtSettings__Issuer");
    if (!string.IsNullOrEmpty(jwtIssuer))
    {
        builder.Configuration["JwtSettings:Issuer"] = jwtIssuer;
    }

    var jwtAudience = Environment.GetEnvironmentVariable("JwtSettings__Audience");
    if (!string.IsNullOrEmpty(jwtAudience))
    {
        builder.Configuration["JwtSettings:Audience"] = jwtAudience;
    }
}