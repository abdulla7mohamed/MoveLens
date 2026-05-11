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

// FIX: Place.cs uses Entertainment.Enums.OutingMood alias
// So seed must use Entertainment enum values only (1-4)
// Users.Enums.OutingMood has Adventure=5, Cultural=6 — NOT in Entertainment enum
using EntertainmentMood = MoveLens.Domain.Users.Enums.OutingMood;
using UserMood = MoveLens.Domain.Users.Enums.OutingMood;

namespace MoveLens.Infrastructure.Persistence.Data.Initializer;

public sealed class AppDbContextInitializer(
    AppDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<AppDbContextInitializer> logger)
{
    private const string AdminEmail = "abdallahhashem326@gmail.com";
    private const string AdminPassword = "Abdullah2121@";
    private const string UserPassword = "User@12345";

    // ── Entry Points ──────────────────────────────────────────────────────────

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
        // FIX: returns domain User.Id (Guid) — used for Complaints/Notifications/Ratings FK
        var domainIds = new List<Guid>();

        var samples = new[]
        {
            // FIX: use only UserMood values (Users.Enums.OutingMood)
            // Adventure=5 and Cultural=6 exist only in Users enum
            new { FullName = "Ahmed Hassan",   Email = "ahmed.hassan@gmail.com",   Mood = UserMood.Family,    Budget = 350m },
            new { FullName = "Fatma Ali",       Email = "fatma.ali@gmail.com",      Mood = UserMood.Family,    Budget = 500m },
            new { FullName = "Sara Mohamed",    Email = "sara.mohamed@gmail.com",   Mood = UserMood.Romantic,  Budget = 600m },
            new { FullName = "Khaled Nasser",   Email = "khaled.nasser@gmail.com",  Mood = UserMood.Romantic,  Budget = 450m },
            new { FullName = "Omar Ibrahim",    Email = "omar.ibrahim@gmail.com",   Mood = UserMood.Youthful,  Budget = 200m },
            new { FullName = "Nada Youssef",    Email = "nada.youssef@gmail.com",   Mood = UserMood.Youthful,  Budget = 150m },
            new { FullName = "Nour Samir",      Email = "nour.samir@gmail.com",     Mood = UserMood.Calm,      Budget = 300m },
            new { FullName = "Karim Mostafa",   Email = "karim.mostafa@gmail.com",  Mood = UserMood.Adventure, Budget = 400m },
            new { FullName = "Hana Tarek",      Email = "hana.tarek@gmail.com",     Mood = UserMood.Cultural,  Budget = 250m },
            new { FullName = "Youssef Gamal",   Email = "youssef.gamal@gmail.com",  Mood = UserMood.Cultural,  Budget = 320m },
        };

        foreach (var s in samples)
        {
            var existing = await userManager.FindByEmailAsync(s.Email);
            if (existing is not null)
            {
                // Return existing domain user ID
                var existingDomain = await context.Users
                    .FirstOrDefaultAsync(u => u.IdentityId == existing.Id, CancellationToken.None);
                if (existingDomain is not null)
                    domainIds.Add(existingDomain.Id);
                continue;
            }

            var appUser = new AppUser
            {
                UserName = s.Email,
                Email = s.Email,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(appUser, UserPassword);
            if (!result.Succeeded)
            {
                logger.LogWarning("Failed to create user {Email}: {Errors}",
                    s.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                continue;
            }

            await userManager.AddToRoleAsync(appUser, "User");

            // FIX: UserPreferences.Create signature — pass list correctly
            var prefs = UserPreferences.Create(
                moods: [s.Mood],
                language: PreferredLanguage.English,
                maxBudget: s.Budget,
                governorates: []);

            // FIX: use !IsError
            var domain = User.Create(s.FullName, appUser.Id, prefs);
            if (!domain.IsError)
            {
                await context.Users.AddAsync(domain.Value, ct);
                domainIds.Add(domain.Value.Id);
            }
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} sample users.", samples.Length);
        return domainIds;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 3. GOVERNORATE
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<Guid> SeedGovernorateAsync(CancellationToken ct)
    {
        if (await context.Governorates.AnyAsync(ct))
            return await context.Governorates.Select(g => g.Id).FirstAsync(ct);

        var result = Governorate.Create("Alexandria");
        if (result.IsError)
        {
            logger.LogError("Governorate creation failed.");
            throw new InvalidOperationException("Cannot seed governorate.");
        }

        await context.Governorates.AddAsync(result.Value, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Governorate seeded: Alexandria");
        return result.Value.Id;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 4. STATIONS
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedStationsAsync(Guid governorateId, CancellationToken ct)
    {
        if (await context.Stations.AnyAsync(ct))
            return await context.Stations.Select(s => s.Id).ToListAsync(ct);

        var stationData = new[]
        {
            new { Name = "Sidi Gaber Station",   Lat = 31.2084, Lng = 29.9553 },
            new { Name = "Miami Station",         Lat = 31.2452, Lng = 29.9624 },
            new { Name = "Raml Station",          Lat = 31.2001, Lng = 29.9020 },
            new { Name = "Montazah Station",      Lat = 31.2803, Lng = 30.0110 },
            new { Name = "Sporting Station",      Lat = 31.2194, Lng = 29.9347 },
            new { Name = "Camp Shezar Station",   Lat = 31.2050, Lng = 29.8859 },
            new { Name = "Bab Sharq Station",     Lat = 31.2012, Lng = 29.9142 },
            new { Name = "Victoria Station",      Lat = 31.2584, Lng = 29.9921 },
            new { Name = "Mandara Station",       Lat = 31.2700, Lng = 30.0006 },
            new { Name = "Qaitbay Station",       Lat = 31.2148, Lng = 29.8852 },
        };

        var ids = new List<Guid>();
        foreach (var s in stationData)
        {
            var result = Station.Create(governorateId, s.Name, s.Lat, s.Lng);
            if (result.IsError)
            {
                logger.LogWarning("Station creation failed for {Name}", s.Name);
                continue;
            }
            await context.Stations.AddAsync(result.Value, ct);
            ids.Add(result.Value.Id);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} stations.", ids.Count);
        return ids;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 5. TRANSPORT ROUTES
    // ══════════════════════════════════════════════════════════════════════════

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
            new { From=0, To=1, Type=TransportType.Metro,    Name="Metro — Sidi Gaber → Miami",         Dur=8,  Fare=5m,  Wait=5  },
            new { From=1, To=2, Type=TransportType.Metro,    Name="Metro — Miami → Raml",               Dur=15, Fare=7m,  Wait=5  },
            new { From=0, To=4, Type=TransportType.Metro,    Name="Metro — Sidi Gaber → Sporting",      Dur=6,  Fare=4m,  Wait=3  },
            new { From=4, To=2, Type=TransportType.Metro,    Name="Metro — Sporting → Raml",            Dur=10, Fare=5m,  Wait=5  },
            new { From=2, To=3, Type=TransportType.Bus,      Name="Bus 22 — Raml → Montazah",           Dur=35, Fare=4m,  Wait=10 },
            new { From=3, To=7, Type=TransportType.Bus,      Name="Bus 55 — Montazah → Victoria",       Dur=20, Fare=3m,  Wait=8  },
            new { From=2, To=5, Type=TransportType.Bus,      Name="Bus 7 — Raml → Camp Shezar",         Dur=12, Fare=3m,  Wait=7  },
            new { From=5, To=9, Type=TransportType.Microbus, Name="Microbus — Camp Shezar → Qaitbay",   Dur=10, Fare=2m,  Wait=0  },
            new { From=0, To=6, Type=TransportType.Microbus, Name="Microbus — Sidi Gaber → Bab Sharq",  Dur=18, Fare=3m,  Wait=0  },
            new { From=6, To=9, Type=TransportType.Microbus, Name="Microbus — Bab Sharq → Qaitbay",     Dur=8,  Fare=2m,  Wait=0  },
            new { From=0, To=3, Type=TransportType.Train,    Name="Train — Sidi Gaber → Montazah",      Dur=25, Fare=8m,  Wait=15 },
            new { From=9, To=2, Type=TransportType.Boat,     Name="Boat — Qaitbay → Raml (Coastal)",    Dur=40, Fare=15m, Wait=20 },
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
        if (await context.Places.AnyAsync(ct))
            return await context.Places.Select(p => p.Id).ToListAsync(ct);

        var places = new[]
        {
            new { Name  = "Alexandria National Museum",
                  Desc  = "Rich collection of Alexandria ancient history.",
                  Cat   = PlaceCategory.Museum,
                  Lat   = 31.2017, Lng = 29.9049,
                  Addr  = "Tariq Al-Horreya, Alexandria",
                  // FIX: only use moods that exist in Entertainment.Enums.OutingMood (1-4)
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Family,   EntertainmentMood.Calm },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/museum.jpg" } },

            new { Name  = "Bibliotheca Alexandrina",
                  Desc  = "Modern iconic library and cultural center.",
                  Cat   = PlaceCategory.Landmark,
                  Lat   = 31.2089, Lng = 29.9090,
                  Addr  = "Shatby, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Calm, EntertainmentMood.Family },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/bibliotheca.jpg" } },

            new { Name  = "Montazah Royal Gardens",
                  Desc  = "Stunning royal gardens by the sea.",
                  Cat   = PlaceCategory.Park,
                  Lat   = 31.2803, Lng = 30.0111,
                  Addr  = "Montazah, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Family, EntertainmentMood.Romantic, EntertainmentMood.Calm },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/montazah.jpg" } },

            new { Name  = "Alexandria Beach",
                  Desc  = "Popular public beach along the Mediterranean.",
                  Cat   = PlaceCategory.Beach,
                  Lat   = 31.2400, Lng = 29.9500,
                  Addr  = "Corniche, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Youthful, EntertainmentMood.Family },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/beach.jpg" } },

            new { Name  = "City Centre Alexandria",
                  Desc  = "Large shopping mall with international brands.",
                  Cat   = PlaceCategory.ShoppingMall,
                  Lat   = 31.2290, Lng = 29.9590,
                  Addr  = "Smouha, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Youthful, EntertainmentMood.Family },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/mall.jpg" } },

            new { Name  = "Qaitbay Citadel",
                  Desc  = "15th-century fortress on the Mediterranean coast.",
                  Cat   = PlaceCategory.Landmark,
                  Lat   = 31.2148, Lng = 29.8852,
                  Addr  = "Anfoushi, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Romantic, EntertainmentMood.Family },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/qaitbay.jpg" } },

            new { Name  = "Kom El Dikka Roman Theatre",
                  Desc  = "Ancient Roman amphitheater in the city center.",
                  Cat   = PlaceCategory.Landmark,
                  Lat   = 31.1978, Lng = 29.8992,
                  Addr  = "El Gomruk, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Calm, EntertainmentMood.Family },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/theatre.jpg" } },

            new { Name  = "Stanley Beach",
                  Desc  = "Iconic beach with the historic Stanley Bridge.",
                  Cat   = PlaceCategory.Beach,
                  Lat   = 31.2360, Lng = 29.9659,
                  Addr  = "Stanley, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Romantic, EntertainmentMood.Youthful },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/stanley.jpg" } },

            new { Name  = "Family Park Alexandria",
                  Desc  = "Spacious park with children activities.",
                  Cat   = PlaceCategory.Park,
                  Lat   = 31.2200, Lng = 29.9400,
                  Addr  = "Sidi Gaber, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Family, EntertainmentMood.Calm },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/park.jpg" } },

            new { Name  = "El-Shallalat Garden",
                  Desc  = "Peaceful historic garden in central Alexandria.",
                  Cat   = PlaceCategory.Park,
                  Lat   = 31.2030, Lng = 29.9100,
                  Addr  = "El-Shallalat, Alexandria",
                  Moods = new List<EntertainmentMood>{ EntertainmentMood.Calm, EntertainmentMood.Romantic },
                  Photos = new List<string>{ "https://cdn.movelens.app/places/shallalat.jpg" } },
        };

        var ids = new List<Guid>();

        foreach (var p in places)
        {
            var result = Place.Create(
                governorateId, p.Name, p.Desc, p.Cat,
                p.Lat, p.Lng, p.Addr,
                p.Moods, p.Photos);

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
        logger.LogInformation("Seeded {Count} places.", ids.Count);
        return ids;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // 7. RESTAURANTS
    // ══════════════════════════════════════════════════════════════════════════

    private async Task<List<Guid>> SeedRestaurantsAsync(Guid governorateId, CancellationToken ct)
    {
        if (await context.Restaurants.AnyAsync(ct))
            return await context.Restaurants.Select(r => r.Id).ToListAsync(ct);

        var restaurants = new[]
        {
            new { Name="Tikka Grill",        Desc="Egyptian grilled meat and seafood.",
                  Phone="+20122000001", Lat=31.2100, Lng=29.9100,
                  Addr="Corniche El Nil, Alexandria", Hours="12:00 PM - 11:00 PM",
                  HasOffer=true,  OfferTitle="20% off grills on Fridays" },

            new { Name="White and Blue",     Desc="Seafood restaurant with Mediterranean view.",
                  Phone="+20122000002", Lat=31.2200, Lng=29.9350,
                  Addr="Stanley, Alexandria", Hours="11:00 AM - 12:00 AM",
                  HasOffer=false, OfferTitle="" },

            new { Name="Abou El Sid",        Desc="Classic Egyptian cuisine in cozy setting.",
                  Phone="+20122000003", Lat=31.2000, Lng=29.9050,
                  Addr="Raml Station, Alexandria", Hours="1:00 PM - 11:00 PM",
                  HasOffer=true,  OfferTitle="Family meal deal 4 dishes for 200 EGP" },

            new { Name="Burger Fuel",        Desc="Premium burgers and loaded fries.",
                  Phone="+20122000004", Lat=31.2290, Lng=29.9600,
                  Addr="City Centre Smouha", Hours="10:00 AM - 11:00 PM",
                  HasOffer=false, OfferTitle="" },

            new { Name="Koshary El Tahrir",  Desc="Authentic Egyptian koshary since 1950.",
                  Phone="+20122000005", Lat=31.1990, Lng=29.9010,
                  Addr="Tahrir Sq, Alexandria", Hours="9:00 AM - 10:00 PM",
                  HasOffer=true,  OfferTitle="Large koshary for 20 EGP" },

            new { Name="La Piazza",          Desc="Italian pizza and pasta restaurant.",
                  Phone="+20122000006", Lat=31.2360, Lng=29.9660,
                  Addr="Stanley, Alexandria", Hours="12:00 PM - 12:00 AM",
                  HasOffer=false, OfferTitle="" },

            new { Name="El Mawardy Fish",    Desc="Fresh fish and seafood, locals favourite.",
                  Phone="+20122000007", Lat=31.2150, Lng=29.8870,
                  Addr="Anfoushi, Alexandria", Hours="10:00 AM - 9:00 PM",
                  HasOffer=true,  OfferTitle="Catch of the day 15% discount" },

            new { Name="Cafe Riche",         Desc="Historic cafe with Egyptian pastries.",
                  Phone="+20122000008", Lat=31.2010, Lng=29.9025,
                  Addr="Raml, Alexandria", Hours="7:00 AM - 11:00 PM",
                  HasOffer=false, OfferTitle="" },

            new { Name="Maison Thomas",      Desc="Famous pizza house since 1922.",
                  Phone="+20122000009", Lat=31.2080, Lng=29.9080,
                  Addr="26th of July St, Alexandria", Hours="11:00 AM - 11:00 PM",
                  HasOffer=false, OfferTitle="" },

            new { Name="Harvest Restaurant", Desc="International buffet with sea view.",
                  Phone="+20122000010", Lat=31.2800, Lng=30.0100,
                  Addr="Montazah, Alexandria", Hours="12:00 PM - 11:00 PM",
                  HasOffer=true,  OfferTitle="Weekend brunch kids eat free" },
        };

        var ids = new List<Guid>();

        foreach (var r in restaurants)
        {
            var result = Restaurant.Create(
                governorateId, r.Name, r.Desc, r.Phone,
                r.Lat, r.Lng, r.Addr, r.Hours,
                ["https://cdn.movelens.app/restaurants/default.jpg"]);

            if (result.IsError)
            {
                logger.LogWarning("Restaurant creation failed: {Name}", r.Name);
                continue;
            }

            var restaurant = result.Value;

            if (r.HasOffer)
                restaurant.AddOffer(r.OfferTitle, "Limited time offer.", 15m,
                    DateTime.UtcNow.AddDays(30));

            await context.Restaurants.AddAsync(restaurant, ct);
            ids.Add(restaurant.Id);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} restaurants.", ids.Count);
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
                  Body ="Qaitbay Citadel is now available to explore on MoveLens!" },
            new { Type=NotificationType.RestaurantOffer,
                  Title="Offer at El Mawardy Fish",
                  Body ="15% off catch of the day this weekend only!" },
            new { Type=NotificationType.ComplaintUpdate,
                  Title="Complaint Resolved",
                  Body ="Your overcharging complaint is resolved. You earned 10 points!" },
            new { Type=NotificationType.SystemMessage,
                  Title="Welcome to MoveLens!",
                  Body ="Explore Alexandria best transport, places, and food." },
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
            (0, 0, 5.0, "Stunning museum, very well organized."),
            (0, 1, 4.0, "Great history but crowded on weekends."),
            (1, 2, 5.0, "Bibliotheca is one of the wonders of Alexandria!"),
            (1, 3, 4.5, "Incredible architecture, must visit."),
            (2, 4, 4.0, "Beautiful gardens, perfect for families."),
            (2, 5, 4.5, "Loved the sea view from the gardens."),
            (3, 0, 4.5, "Love the beach — clean and well maintained."),
            (3, 6, 3.5, "Nice but gets crowded in summer."),
            (4, 1, 3.5, "Good mall, limited parking though."),
            (5, 2, 5.0, "Qaitbay Citadel is breathtaking at sunset."),
            (5, 7, 4.8, "Incredible fortress, highly recommended."),
            (6, 3, 4.2, "Fascinating history, guides were very helpful."),
            (7, 4, 4.7, "Stanley Beach is romantic and beautiful."),
            (8, 5, 4.0, "Great family park with good facilities."),
            (9, 6, 3.8, "Nice garden but needs better maintenance."),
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
            (0, 0, 5.0, "Best grilled meat in Alexandria!"),
            (1, 1, 4.7, "White and Blue — the view alone is worth it."),
            (2, 2, 4.5, "Authentic Egyptian food at its finest."),
            (3, 3, 4.0, "Great burgers, will come back."),
            (4, 4, 5.0, "Best koshary I have ever had. Legendary."),
            (5, 5, 4.2, "Excellent pasta and friendly staff."),
            (6, 6, 4.8, "El Mawardy fish is always fresh. Highly recommended."),
            (7, 7, 4.0, "Lovely historic cafe, great pastries."),
            (8, 8, 4.5, "Maison Thomas pizza is a classic, never disappoints."),
            (9, 9, 4.3, "Great buffet variety and beautiful sea view."),
            // Cross ratings — user 0 also rates restaurant 1 (different pair)
            (0, 1, 4.5, "Great food but service can be slow."),
            (1, 0, 4.8, "Incredible seafood selection."),
            (2, 3, 4.0, "Cozy atmosphere and good prices."),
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