using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Common.Interfaces.Notifications;
using MoveLens.Application.Common.Interfaces.Services;
using MoveLens.Application.Common.Settings;
using MoveLens.Application.Features.Transport.Services;
using MoveLens.Domain.Complaints.Abstractions;
using MoveLens.Domain.Entertainment.Abstractions;
using MoveLens.Domain.Notifications.Abstractions;
using MoveLens.Domain.Restaurants.Abstractions;
using MoveLens.Domain.Transport.Abstractions;
using MoveLens.Domain.Users.Abstraction;
using MoveLens.Infrastructure.Caching;
using MoveLens.Infrastructure.ExternalServices;
using MoveLens.Infrastructure.Identity;
using MoveLens.Infrastructure.Services;
using MoveLens.Infrastructure.Persistence;
using MoveLens.Infrastructure.Persistence.Data.Initializer;
using MoveLens.Infrastructure.Persistence.Repositories.Complaints;
using MoveLens.Infrastructure.Persistence.Repositories.Entertainment;
using MoveLens.Infrastructure.Persistence.Repositories.Notifications;
using MoveLens.Infrastructure.Persistence.Repositories.Transport;
using MoveLens.Infrastructure.Persistence.Repositories.Users;
using MoveLens.Infrastructure.Persistence.Restaurants;
using MoveLens.Infrastructure.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MoveLens.Infrastructure.Persistence.Repositories.Favorites;
using MoveLens.Domain.Favorites.Abstraction;

namespace MoveLens.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        services
            .AddSettings(configuration)
            .AddMemoryCache()
            .AddDatabase(configuration)
            .AddIdentityServices()
            .AddJwtAuthentication(configuration)
            .AddRepositories()
            .AddEmailService()
            .AddSocialAuth()
            .AddTransport()
            .AddNotifications()
            .AddAIServices(configuration)
            .BackgroundJobs(configuration);

        return services;
    }
    private static IServiceCollection BackgroundJobs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(connectionString));

        // Temporarily disabled to stop background polling.
        // services.AddHangfireServer();

        return services;
    }

    private static IServiceCollection AddSettings(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        services.Configure<OtpSettings>(
            configuration.GetSection(OtpSettings.SectionName));

        services.Configure<GmailSettings>(
            configuration.GetSection(GmailSettings.SectionName));

        services.Configure<SocialAuthSettings>(
            configuration.GetSection(SocialAuthSettings.SectionName));

        return services;
    }

    private static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IAppDbContext>(sp =>
            sp.GetRequiredService<AppDbContext>());

        services.AddScoped<AppDbContextInitializer>();
        return services;
    }

    private static IServiceCollection AddIdentityServices(
        this IServiceCollection services)
    {
        services
            .AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOtpService, OtpService>();

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwt = configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()!;

        services
            .AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier,
                };
            });

        services.AddScoped<ITokenProvider, TokenProvider>();
        return services;
    }


        public static IServiceCollection AddTransport(this IServiceCollection services)
        {

        services.AddScoped<IRouteWeightCalculator, RouteWeightCalculator>();

        services.AddScoped<ITransportCacheService, TransportCacheService>();
        return services;
        }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IGovernorateRepository, GovernorateRepository>();
        services.AddScoped<IStationRepository,StationRepository>();
        services.AddScoped<ITransportRouteRepository,TransportRouteRepository>();
        services.AddScoped<IComplaintRepository,ComplaintRepository>();
        services.AddScoped<IPlaceRepository, PlaceRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();    
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();


        return services;
    }

    private static IServiceCollection AddEmailService(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, GmailEmailService>();
        services.AddScoped<IEmailTempService, EmailTemplateService>();
        return services;
    }
    public static IServiceCollection AddNotifications(this IServiceCollection services)
    {
        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddHttpClient<IPushNotificationService,FirebasePushNotificationService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(10);
            });

        return services;
    }
    public static IServiceCollection AddAIServices(
      this IServiceCollection services,
      IConfiguration configuration)
    {

        services.Configure<AiApiSettings>(configuration.GetSection(AiApiSettings.SectionName));

        services.AddHttpClient("AiApiClient", client =>
        {
            var settings = configuration.GetSection(AiApiSettings.SectionName).Get<AiApiSettings>();
            client.BaseAddress = new Uri(settings?.BaseUrl ?? "https://smart-transport-ai-production.up.railway.app");
            client.Timeout = TimeSpan.FromSeconds(60);
        });

      
        services.AddScoped<IAiService, AiService>();

        return services;
    }
    private static IServiceCollection AddSocialAuth(this IServiceCollection services)
    {
        services.AddHttpClient("Facebook", client =>
        {
            client.BaseAddress = new Uri("https://graph.facebook.com/v19.0/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<ISocialAuthService, SocialAuthService>();
        return services;
    }
}