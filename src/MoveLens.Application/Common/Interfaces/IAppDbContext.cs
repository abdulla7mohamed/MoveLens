using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Favorites.Entities;
using MoveLens.Domain.Identity;
using MoveLens.Domain.Notifications.Entities;
using MoveLens.Domain.Restaurants.Entities;
using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Users.Entities;

namespace MoveLens.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<User> Users { get; }
        DbSet<RefreshToken> RefreshTokens { get; }
        public DbSet<Governorate> Governorates { get; }
        public DbSet<Station> Stations { get; }
        public DbSet<TransportRoute> TransportRoutes { get; }
        public DbSet<Complaint> Complaints { get; }
        public DbSet<Place> Places { get; }
        public DbSet<PlaceRating> PlaceRatings { get; }
        public DbSet<Restaurant> Restaurants { get; }    
        public DbSet<RestaurantRating> RestaurantRatings { get; }
        public DbSet<Notification> Notifications { get; }
        public DbSet<Favorite> Favorites { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
