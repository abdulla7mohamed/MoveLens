using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Entertainment.Entities;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Entertainment
{
    public sealed class PlaceRatingConfiguration : IEntityTypeConfiguration<PlaceRating>
    {
        public void Configure(EntityTypeBuilder<PlaceRating> builder)
        {
            builder.ToTable("PlaceRatings");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedNever();
            builder.Property(r => r.PlaceId).IsRequired();
            builder.Property(r => r.UserId).IsRequired();
            builder.Property(r => r.Rating).HasColumnType("decimal(3,2)").IsRequired();
            builder.Property(r => r.Review).HasMaxLength(500);
            builder.Property(r => r.CreatedAtUtc).IsRequired();

            // One rating per user per place
            builder.HasIndex(r => new { r.PlaceId, r.UserId }).IsUnique();
            builder.Ignore(r => r.DomainEvents);
        }
    }
}
