    
using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Domain.Common;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Favorites.Entities;
using MoveLens.Domain.Identity;
using MoveLens.Domain.Notifications.Entities;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Users.Entities;
using MoveLens.Infrastructure.Identity;
namespace MoveLens.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
    : IdentityDbContext<AppUser>(options) , IAppDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<TransportRoute> TransportRoutes => Set<TransportRoute>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<PlaceRating> PlaceRatings => Set<PlaceRating>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantRating> RestaurantRatings => Set<RestaurantRating>();
    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var result = await base.SaveChangesAsync(ct);

        await DispatchDomainEventsAsync(ct);

        return result;
    }


    private async Task DispatchDomainEventsAsync(CancellationToken ct)
    {
        var domainEntities = ChangeTracker
            .Entries<Entity>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        domainEntities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            await mediator.Publish(domainEvent, ct);
        }
    }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}