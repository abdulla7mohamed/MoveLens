using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Notifications.Entities;
using MoveLens.Domain.Notifications.Enums;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;
using MoveLens.Domain.Users.Entities;
using MoveLens.Domain.Users.Enums;
using MoveLens.Domain.Users.ValueObjects;
using MoveLens.Infrastructure.Identity;

using MoveLens.Infrastructure.Persistence.Data.Constants;
using EntertainmentMood = MoveLens.Domain.Entertainment.Enums.OutingMood;
using UserMood = MoveLens.Domain.Entertainment.Enums.OutingMood;

namespace MoveLens.Infrastructure.Persistence.Data.Initializer;

public sealed class AppDbContextInitializer(
    AppDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<AppDbContextInitializer> logger)
{
    private const string AdminEmail = "abdallahhashem326@gmail.com";
    private const string AdminPassword = "Abdullah2121@";
    private const string UserPassword = "User1234@";



    public async Task MigrateAsync(CancellationToken ct = default)
    {
        try
        {
            await context.Database.MigrateAsync(ct);
            logger.LogInformation("Migration completed.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration failed.");
            throw;
        }
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        try
        {
            // Strict FK dependency order
            await SeedRolesAsync();
            var domainUserIds = await SeedUsersAsync(ct);
            var governorateId = await SeedGovernorateAsync(ct);
            var stationIds = await SeedStationsAsync(governorateId, ct);
            await SeedTransportRoutesAsync(stationIds, ct);
            var placeIds = await SeedPlacesAsync(governorateId, ct);
            var restaurantIds = await SeedRestaurantsAsync(governorateId, ct);
            await SeedComplaintsAsync(domainUserIds, stationIds, ct);
            await SeedNotificationsAsync(domainUserIds, ct);
            await SeedPlaceRatingsAsync(placeIds, domainUserIds, ct);
            await SeedRestaurantRatingsAsync(restaurantIds, domainUserIds, ct);

            logger.LogInformation("Seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seeding failed — {Message}", ex.Message);
            throw;
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 1. ROLES
    // ══════════════════════════════════════════════════════════════════════════

    private async Task SeedRolesAsync()
    {
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Role '{Role}' created.", role);
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 2. USERS — returns domain User IDs (Guid) for FK use
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedUsersAsync(CancellationToken ct)
    {
        await SeedAdminAsync(ct);
        return await SeedSampleUsersAsync(ct);
    }

    private async Task SeedAdminAsync(CancellationToken ct)
    {
        if (await userManager.FindByEmailAsync(AdminEmail) is not null) return;

        var appUser = new AppUser
        {
            UserName = AdminEmail,
            Email = AdminEmail,
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(appUser, AdminPassword);
        if (!result.Succeeded)
        {
            logger.LogError("Admin creation failed: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(appUser, "Admin");
        await userManager.AddToRoleAsync(appUser, "User");

        // FIX: use !IsError not IsSuccess
        var domain = User.Create("MoveLens Admin", appUser.Id, UserPreferences.Default);
        if (!domain.IsError)
        {
            await context.Users.AddAsync(domain.Value, ct);
            await context.SaveChangesAsync(ct);
        }

        logger.LogInformation("Admin seeded: {Email}", AdminEmail);
    }

    private async Task<List<Guid>> SeedSampleUsersAsync(CancellationToken ct)
    {
        var domainIds = new List<Guid>();

        foreach (var u in SeedDataConstants.Users.All)
        {
            var appUser = await userManager.FindByEmailAsync(u.Email);
            if (appUser == null)
            {
                appUser = new AppUser { UserName = u.Email, Email = u.Email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(appUser, UserPassword);
                if (!result.Succeeded) continue;
                await userManager.AddToRoleAsync(appUser, "User");
            }

            var domainUser = await context.Users.FirstOrDefaultAsync(x => x.IdentityId == appUser.Id, ct);
            if (domainUser == null)
            {
                var result = User.Create(u.FullName, appUser.Id, UserPreferences.Default, u.Id);
                if (result.IsError) continue;
                
                domainUser = result.Value;
                await context.Users.AddAsync(domainUser, ct);
                await context.SaveChangesAsync(ct);
            }
            domainIds.Add(domainUser.Id);
        }

        return domainIds;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 3. GOVERNORATE
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<Guid> SeedGovernorateAsync(CancellationToken ct)
    {
        if (await context.Governorates.AnyAsync(g => g.Id == SeedDataConstants.Governorates.CairoId, ct))
            return SeedDataConstants.Governorates.CairoId;

        var existing = await context.Governorates
            .FirstOrDefaultAsync(g => g.Name == SeedDataConstants.Governorates.CairoName, ct);

        if (existing is not null) return existing.Id;

        var result = Governorate.Create(SeedDataConstants.Governorates.CairoName, SeedDataConstants.Governorates.CairoId);
        if (result.IsError)
        {
            logger.LogError("Governorate creation failed.");
            throw new InvalidOperationException("Cannot seed governorate.");
        }

        await context.Governorates.AddAsync(result.Value, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Governorate seeded: Cairo");
        return result.Value.Id;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 4. STATIONS
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedStationsAsync(Guid governorateId, CancellationToken ct)
    {
        var ids = new List<Guid>();
        foreach (var s in SeedDataConstants.Stations.All)
        {
            var exists = await context.Stations.AnyAsync(x => x.Id == s.Id, ct) ||
                         await context.Stations.AnyAsync(x => x.Name == s.Name, ct);

            if (exists)
            {
                var id = await context.Stations
                    .Where(x => x.Id == s.Id || x.Name == s.Name)
                    .Select(x => x.Id)
                    .FirstAsync(ct);
                ids.Add(id);
                continue;
            }

            var result = Station.Create(governorateId, s.Name, s.Id);
            if (result.IsError)
            {
                logger.LogWarning("Station creation failed for {Name}", s.Name);
                continue;
            }
            await context.Stations.AddAsync(result.Value, ct);
            ids.Add(result.Value.Id);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded stations.");
        return ids;
    }


    private async Task SeedTransportRoutesAsync(List<Guid> stationIds, CancellationToken ct)
    {
        if (await context.TransportRoutes.AnyAsync(ct)) return;
        if (stationIds.Count < 10)
        {
            logger.LogWarning("Not enough stations to seed routes.");
            return;
        }

        var routes = new[]
        {
            new { From=0, To=1, Type=TransportType.Metro,    Name="Metro Line 1 — Ramses → Sadat",      Dur=5,  Fare=6m,  Wait=4  },
            new { From=1, To=6, Type=TransportType.Metro,    Name="Metro Line 1 — Sadat → Helwan",      Dur=35, Fare=12m, Wait=5  },
            new { From=0, To=7, Type=TransportType.Metro,    Name="Metro Line 1 — Ramses → El Marg",    Dur=25, Fare=10m, Wait=5  },
            new { From=9, To=2, Type=TransportType.Metro,    Name="Metro Line 2 — Shubra → Attaba",     Dur=12, Fare=8m,  Wait=4  },
            new { From=2, To=1, Type=TransportType.Metro,    Name="Metro Line 2 — Attaba → Sadat",      Dur=4,  Fare=6m,  Wait=3  },
            new { From=4, To=2, Type=TransportType.Metro,    Name="Metro Line 3 — Heliopolis → Attaba", Dur=18, Fare=10m, Wait=6  },
            new { From=1, To=8, Type=TransportType.Bus,      Name="Bus 102 — Sadat → Zamalek",          Dur=15, Fare=7m,  Wait=12 },
            new { From=8, To=4, Type=TransportType.Bus,      Name="Bus 55 — Zamalek → Heliopolis",      Dur=45, Fare=12m, Wait=15 },
            new { From=0, To=4, Type=TransportType.Bus,      Name="Bus 22 — Ramses → Heliopolis",       Dur=30, Fare=10m, Wait=10 },
            new { From=1, To=5, Type=TransportType.Microbus, Name="Microbus — Sadat → Maadi",           Dur=25, Fare=8m,  Wait=0  },
            new { From=5, To=6, Type=TransportType.Microbus, Name="Microbus — Maadi → Helwan",          Dur=20, Fare=6m,  Wait=0  },
            new { From=0, To=3, Type=TransportType.Bus,      Name="Bus 7 — Ramses → Abbassia",          Dur=15, Fare=7m,  Wait=8  },
        };

        int seeded = 0;
        foreach (var r in routes)
        {
            if (r.From >= stationIds.Count || r.To >= stationIds.Count) continue;

            var result = TransportRoute.Create(
                stationIds[r.From], stationIds[r.To],
                r.Type, r.Name, r.Dur, r.Fare, r.Wait);

            if (result.IsError)
            {
                logger.LogWarning("Route creation failed: {Name}", r.Name);
                continue;
            }

            await context.TransportRoutes.AddAsync(result.Value, ct);
            seeded++;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} transport routes.", seeded);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 6. PLACES
    // FIX: Use EntertainmentMood (alias for Entertainment.Enums.OutingMood)
    // because Place.Create accepts Entertainment.Enums.OutingMood
    // Adventure & Cultural are NOT in Entertainment enum — use Family/Romantic/Youthful/Calm only
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedPlacesAsync(Guid governorateId, CancellationToken ct)
    {
        var ids = new List<Guid>();

        foreach (var p in SeedDataConstants.Places.All)
        {
            var exists = await context.Places.AnyAsync(x => x.Id == p.Id, ct) ||
                         await context.Places.AnyAsync(x => x.Name == p.Name, ct);

            if (exists)
            {
                var id = await context.Places
                    .Where(x => x.Id == p.Id || x.Name == p.Name)
                    .Select(x => x.Id)
                    .FirstAsync(ct);
                ids.Add(id);
                continue;
            }

            var result = Place.Create(
                governorateId, p.Name, p.Desc, p.Cat,
                p.Addr,
                p.Moods, p.Photos,
                id: p.Id);

            if (result.IsError)
            {
                logger.LogWarning("Place creation failed: {Name} — {Error}",
                    p.Name, result.TopError.Description);
                continue;
            }

            await context.Places.AddAsync(result.Value, ct);
            ids.Add(result.Value.Id);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded places.");
        return ids;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 7. RESTAURANTS
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedRestaurantsAsync(Guid governorateId, CancellationToken ct)
    {
        var ids = new List<Guid>();

        foreach (var r in SeedDataConstants.Restaurants.All)
        {
            var exists = await context.Restaurants.AnyAsync(x => x.Id == r.Id, ct) ||
                         await context.Restaurants.AnyAsync(x => x.Name == r.Name, ct);

            if (exists)
            {
                var id = await context.Restaurants
                    .Where(x => x.Id == r.Id || x.Name == r.Name)
                    .Select(x => x.Id)
                    .FirstAsync(ct);
                ids.Add(id);
                continue;
            }

            var result = Restaurant.Create(
                governorateId, r.Name, r.Desc, r.Phone,
                r.Addr, r.Hours,
                r.Photos,
                id: r.Id);

            if (result.IsError)
            {
                logger.LogWarning("Restaurant creation failed: {Name}", r.Name);
                continue;
            }

            var restaurant = result.Value;

            if (r.HasOffer)
                restaurant.AddOffer(r.OfferTitle, "Limited time offer for MoveLens users.", 15m,
                    DateTime.UtcNow.AddDays(30));

            await context.Restaurants.AddAsync(restaurant, ct);
            ids.Add(restaurant.Id);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded restaurants.");
        return ids;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 8. COMPLAINTS
    // FIX: use domainUserIds (Guid) not identityIds
    // FIX: Complaint.Create takes Guid userId = domain user ID
    // ══════════════════════════════════════════════════════════════════════════

    private async Task SeedComplaintsAsync(
        List<Guid> domainUserIds, List<Guid> stationIds, CancellationToken ct)
    {
        if (await context.Complaints.AnyAsync(ct)) return;
        if (domainUserIds.Count == 0 || stationIds.Count == 0) return;

        var routeId = stationIds.Count > 0 ? stationIds[0] : (Guid?)null;

        var complaints = new[]
        {
            new { UserIdx=0, Type=ComplaintType.Overcharging,
                  Desc="Driver charged 25 EGP instead of official 5 EGP fare.",
                  Status=ComplaintStatus.Resolved,    Note=(string?)"Validated. Points awarded." },
            new { UserIdx=1, Type=ComplaintType.Rudeness,
                  Desc="Driver refused to stop at the correct station.",
                  Status=ComplaintStatus.UnderReview, Note=(string?)null },
            new { UserIdx=2, Type=ComplaintType.VehicleCondition,
                  Desc="Microbus had broken windows and no AC.",
                  Status=ComplaintStatus.Pending,     Note=(string?)null },
            new { UserIdx=3, Type=ComplaintType.RouteDeviation,
                  Desc="Bus took a completely different route.",
                  Status=ComplaintStatus.Rejected,    Note=(string?)"Not confirmed by GPS." },
            new { UserIdx=4, Type=ComplaintType.Other,
                  Desc="Station was extremely overcrowded.",
                  Status=ComplaintStatus.Pending,     Note=(string?)null },
        };

        int seeded = 0;
        foreach (var c in complaints)
        {
            if (c.UserIdx >= domainUserIds.Count) continue;

            var result = Complaint.Create(
                domainUserIds[c.UserIdx], routeId, c.Type, c.Desc);

            if (result.IsError)
            {
                logger.LogWarning("Complaint creation failed: {Error}", result.TopError.Description);
                continue;
            }

            var complaint = result.Value;
            if (c.Status != ComplaintStatus.Pending)
                complaint.UpdateStatus(c.Status, c.Note);

            await context.Complaints.AddAsync(complaint, ct);
            seeded++;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} complaints.", seeded);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 9. NOTIFICATIONS
    // FIX: use domainUserIds (Guid)
    // ══════════════════════════════════════════════════════════════════════════

    private async Task SeedNotificationsAsync(
        List<Guid> domainUserIds, CancellationToken ct)
    {
        if (await context.Notifications.AnyAsync(ct)) return;
        if (domainUserIds.Count == 0) return;

        var templates = new[]
        {
            new { Type=NotificationType.TransportAlert,
                  Title="Metro Line Disruption",
                  Body ="Metro Line 1 is operating with delays due to maintenance." },
            new { Type=NotificationType.EntertainmentAlert,
                  Title="New Place Near You",
                  Body ="The Egyptian Museum is now available to explore on MoveLens!" },
            new { Type=NotificationType.RestaurantOffer,
                  Title="Offer at Sobhy Kaber",
                  Body ="Special mix grill offer available this weekend only!" },
            new { Type=NotificationType.ComplaintUpdate,
                  Title="Complaint Resolved",
                  Body ="Your overcharging complaint is resolved. You earned 10 points!" },
            new { Type=NotificationType.SystemMessage,
                  Title="Welcome to MoveLens!",
                  Body ="Explore Cairo's best transport, places, and food." },
        };

        int seeded = 0;
        foreach (var userId in domainUserIds.Take(5))
        {
            foreach (var t in templates)
            {
                var result = Notification.Create(userId, t.Type, t.Title, t.Body);
                if (result.IsError) continue;
                await context.Notifications.AddAsync(result.Value, ct);
                seeded++;
            }
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} notifications.", seeded);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 10. PLACE RATINGS
    // FIX: unique index = (PlaceId, UserId) — no duplicate (PlaceIdx, UserIdx) combo
    // FIX: use domainUserIds directly
    // ══════════════════════════════════════════════════════════════════════════

    private async Task SeedPlaceRatingsAsync(
        List<Guid> placeIds, List<Guid> domainUserIds, CancellationToken ct)
    {
        if (await context.PlaceRatings.AnyAsync(ct)) return;
        if (placeIds.Count == 0 || domainUserIds.Count == 0) return;

        // FIX: each (PlaceIdx, UserIdx) combination is unique — no duplicates
        var ratings = new (int Pi, int Ui, double R, string? Rev)[]
        {
            (0, 0, 5.0, "The Egyptian Museum is a treasure trove of history. Amazing experience."),
            (0, 1, 4.5, "Incredible collection but can be quite warm inside."),
            (1, 2, 5.0, "Cairo Tower at sunset is the best view of the city!"),
            (1, 3, 4.8, "The Nile looks beautiful from up here."),
            (2, 4, 4.2, "Khan el-Khalili is full of energy and culture. Love the vibes."),
            (2, 5, 4.0, "Great for souvenirs but be prepared to bargain hard."),
            (3, 0, 4.7, "Al-Azhar Park is a green oasis in the middle of Cairo."),
            (3, 6, 4.5, "Perfect for a family picnic with a great view of the Citadel."),
            (4, 1, 4.9, "The Citadel is majestic. The Mosque of Muhammad Ali is stunning."),
            (5, 2, 4.6, "Baron Palace has such a unique architecture, finally open!"),
            (6, 3, 4.4, "Watched a beautiful ballet performance here. Elegant venue."),
            (7, 7, 4.8, "The Coptic churches and synagogue are so peaceful and historic."),
            (8, 4, 4.3, "Huge mall with everything you need, very modern."),
            (9, 5, 4.7, "Walking through Moez Street feels like traveling back in time."),
        };

        int seeded = 0;
        foreach (var (pi, ui, r, rev) in ratings)
        {
            if (pi >= placeIds.Count || ui >= domainUserIds.Count) continue;

            var alreadyExists = await context.PlaceRatings.AnyAsync(
                x => x.PlaceId == placeIds[pi] && x.UserId == domainUserIds[ui], ct);
            if (alreadyExists) continue;

            await context.PlaceRatings.AddAsync(
                new PlaceRating(Guid.NewGuid(), placeIds[pi], domainUserIds[ui], r, rev), ct);
            seeded++;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} place ratings.", seeded);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 11. RESTAURANT RATINGS
    // FIX: unique index = (RestaurantId, UserId) — each user rates each restaurant once
    // FIX: removed duplicate (0,0) and (0,1) same-restaurant ratings
    // ══════════════════════════════════════════════════════════════════════════

    private async Task SeedRestaurantRatingsAsync(
        List<Guid> restaurantIds, List<Guid> domainUserIds, CancellationToken ct)
    {
        if (await context.RestaurantRatings.AnyAsync(ct)) return;
        if (restaurantIds.Count == 0 || domainUserIds.Count == 0) return;

        // FIX: each restaurant index paired with a DIFFERENT user index — no duplicate (Ri, Ui)
        var ratings = new (int Ri, int Ui, double R, string? Rev)[]
        {
            (0, 0, 5.0, "Sobhy Kaber's food is legendary. Best grill in town."),
            (1, 1, 5.0, "Abou Tarek is the gold standard for Koshary."),
            (2, 2, 4.5, "Zooba's breakfast is fresh and delicious."),
            (3, 3, 4.0, "Great atmosphere at Naguib Mahfouz Cafe."),
            (4, 4, 4.8, "Felfela has amazing authentic Egyptian food."),
            (5, 5, 4.7, "Abou Haidar shawerma is a must-try in Heliopolis."),
            (6, 6, 4.9, "Exceptional fine dining experience at Culina."),
            (7, 7, 4.5, "Crimson has the best rooftop view of the Nile in Zamalek."),
            (8, 8, 4.2, "Classic grilled chicken at Andrea, still good as always."),
            (9, 9, 4.6, "Oldish is very cozy and the food feels like home."),
            // Cross ratings
            (0, 1, 4.7, "The meat quality at Sobhy Kaber is unmatched."),
            (1, 0, 4.8, "Quick service and delicious koshary."),
            (2, 3, 4.2, "Love the modern twist on traditional dishes."),
        };

        int seeded = 0;
        foreach (var (ri, ui, r, rev) in ratings)
        {
            if (ri >= restaurantIds.Count || ui >= domainUserIds.Count) continue;

            var alreadyExists = await context.RestaurantRatings.AnyAsync(
                x => x.RestaurantId == restaurantIds[ri] && x.UserId == domainUserIds[ui], ct);
            if (alreadyExists) continue;

            await context.RestaurantRatings.AddAsync(
                new RestaurantRating(Guid.NewGuid(), restaurantIds[ri], domainUserIds[ui], r, rev), ct);
            seeded++;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} restaurant ratings.", seeded);
    }
}

// ── Extension ─────────────────────────────────────────────────────────────────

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