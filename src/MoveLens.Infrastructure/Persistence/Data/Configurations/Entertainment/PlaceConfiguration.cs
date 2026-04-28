using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Users.Enums;
using System.Text.Json;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Entertainment
{
    public sealed class PlaceConfiguration : IEntityTypeConfiguration<Place>
    {
        public void Configure(EntityTypeBuilder<Place> builder)
        {
            builder.ToTable("Places");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedNever();

            builder.Property(p => p.GovernorateId).IsRequired();
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(2000);
            builder.Property(p => p.Category).IsRequired();
            builder.Property(p => p.Latitude).IsRequired();
            builder.Property(p => p.Longitude).IsRequired();
            builder.Property(p => p.Address).HasMaxLength(500);
            builder.Property(p => p.AverageRating)
                .HasColumnType("decimal(3,2)")
                .HasDefaultValue(0.0);
            builder.Property(p => p.RatingCount).HasDefaultValue(0);
            builder.Property(p => p.IsActive).HasDefaultValue(true);

            builder.Property(p => p.CreatedAtUtc).IsRequired();
            builder.Property(p => p.LastModifiedUtc).IsRequired();
            builder.Property(p => p.CreatedBy).HasMaxLength(100);
            builder.Property(p => p.LastModifiedBy).HasMaxLength(100);

            // ✅ JSON columns — no extra tables
            builder.Property(p => p.Moods)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<OutingMood>>(v, (JsonSerializerOptions?)null)!)
                .HasColumnType("nvarchar(200)");

            builder.Property(p => p.PhotoUrls)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!)
                .HasColumnType("nvarchar(2000)");

            builder.HasIndex(p => new { p.GovernorateId, p.Category });
            builder.HasIndex(p => p.AverageRating);
            builder.Ignore(p => p.DomainEvents);
        }
    }
}
