using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Restaurants.Entities;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Restaurants
{
    public sealed class RestaurantRatingConfiguration : IEntityTypeConfiguration<RestaurantRating>
    {
        public void Configure(EntityTypeBuilder<RestaurantRating> builder)
        {
            builder.ToTable("RestaurantRatings");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedNever();
            builder.Property(r => r.RestaurantId).IsRequired();
            builder.Property(r => r.UserId).IsRequired();
            builder.Property(r => r.Rating).HasColumnType("decimal(3,2)").IsRequired();
            builder.Property(r => r.Review).HasMaxLength(500);
            builder.Property(r => r.CreatedAtUtc).IsRequired();
            builder.HasIndex(r => new { r.RestaurantId, r.UserId }).IsUnique();
            builder.Ignore(r => r.DomainEvents);
        }
    }
}
