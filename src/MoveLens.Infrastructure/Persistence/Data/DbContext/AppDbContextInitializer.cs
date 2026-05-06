using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Users.Entities;
using MoveLens.Domain.Users.ValueObjects;
using MoveLens.Infrastructure.Identity;

namespace MoveLens.Infrastructure.Persistence.Data.Initializer;

public sealed class AppDbContextInitializer
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<AppDbContextInitializer> _logger;
    private readonly IConfiguration _configuration;   // ✅ جديد

    public AppDbContextInitializer(
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<AppDbContextInitializer> logger,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
        _configuration = configuration;   // ✅ حقن IConfiguration
    }

    private const string AdminEmail = "abdallahhashem326@gmail.com";
    private const string AdminPassword = "Abdullah2121@";

    public async Task MigrateAsync(CancellationToken ct = default)
    {
        try
        {
            await _context.Database.MigrateAsync(ct);
            _logger.LogInformation("Database migration completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database migration failed.");
            throw;
        }
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        try
        {
            await SeedRolesAsync();
            await SeedAdminAsync(ct);
            _logger.LogInformation("Database seeding completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database seeding failed.");
            throw;
        }
    }

   
    private async Task SeedRolesAsync()
    {
        string[] roles = ["Admin", "User"];

        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
                _logger.LogInformation("Role '{Role}' created.", role);
            }
        }
    }


    private async Task SeedAdminAsync(CancellationToken ct)
    {
        // قراءة الإيميل والباسورد من الإعدادات
        var adminEmail = Environment.GetEnvironmentVariable("AdminCredentials__Email");
        Console.WriteLine("Admin email");
        var adminPassword = Environment.GetEnvironmentVariable("AdminCredentials__Password");
        Console.WriteLine("Admin paswword");
        // تأكيد إن القيم موجودة (اختياري)
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            _logger.LogError("Admin credentials not found in configuration.");
            return;
        }

        var existingUser = await _userManager.FindByEmailAsync(adminEmail);
        if (existingUser is not null)
        {
            if (!existingUser.EmailConfirmed)
            {
                existingUser.EmailConfirmed = true;
                await _userManager.UpdateAsync(existingUser);
                _logger.LogInformation("Admin email confirmed for existing user.");
            }
            return;
        }

        var appUser = new AppUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
        };

        var identityResult = await _userManager.CreateAsync(appUser, adminPassword);
        if (!identityResult.Succeeded)
        {
            _logger.LogError("Failed to create admin: {Errors}",
                string.Join(", ", identityResult.Errors.Select(e => e.Description)));
            return;
        }

        await _userManager.AddToRoleAsync(appUser, "Admin");
        await _userManager.AddToRoleAsync(appUser, "User");

        var userResult = User.Create("MoveLens Admin", appUser.Id, UserPreferences.Default);
        if (!userResult.IsSuccess)
        {
            _logger.LogError("Failed to create admin domain user.");
            return;
        }

        await _context.Users.AddAsync(userResult.Value, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Admin seeded: {Email}", adminEmail);
    }
}


public static class AppDbContextInitializerExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initializer = scope.ServiceProvider
            .GetRequiredService<AppDbContextInitializer>();

        await initializer.MigrateAsync();
        await initializer.SeedAsync();
    }
}

