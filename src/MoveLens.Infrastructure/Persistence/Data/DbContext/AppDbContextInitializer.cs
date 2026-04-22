using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Users.Entities;
using MoveLens.Domain.Users.ValueObjects;
using MoveLens.Infrastructure.Identity;

namespace MoveLens.Infrastructure.Persistence.Data.Initializer;

public sealed class AppDbContextInitializer(
    AppDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<AppDbContextInitializer> logger)
{

    private const string AdminEmail = "abdallahhashem326@gmail.com";
    private const string AdminPassword = "abdullah2121@";

    public async Task MigrateAsync(CancellationToken ct = default)
    {
        try
        {
            await context.Database.MigrateAsync(ct);
            logger.LogInformation("Database migration completed.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database migration failed.");
            throw;
        }
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        try
        {
            await SeedRolesAsync();
            await SeedAdminAsync(ct);
            logger.LogInformation("Database seeding completed.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database seeding failed.");
            throw;
        }
    }

   
    private async Task SeedRolesAsync()
    {
        string[] roles = ["Admin", "User"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Role '{Role}' created.", role);
            }
        }
    }


    private async Task SeedAdminAsync(CancellationToken ct)
    {
        
        if (await userManager.FindByEmailAsync(AdminEmail) is not null)
            return;

        
        var appUser = new AppUser
        {
            UserName = AdminEmail,
            Email = AdminEmail,
            EmailConfirmed = true,
        };

        var identityResult = await userManager.CreateAsync(appUser, AdminPassword);
        if (!identityResult.Succeeded)
        {
            logger.LogError("Failed to create admin: {Errors}",
                string.Join(", ", identityResult.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(appUser, "Admin");
        await userManager.AddToRoleAsync(appUser, "User");

        // 2️⃣ إنشاء Domain User
        var userResult = User.Create("MoveLens Admin", appUser.Id, UserPreferences.Default);
        if (!userResult.IsSuccess)
        {
            logger.LogError("Failed to create admin domain user.");
            return;
        }

        await context.Users.AddAsync(userResult.Value, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Admin seeded: {Email}", AdminEmail);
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

