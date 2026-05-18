using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Entertainment.Entities;
using MoveLens.Domain.Entertainment.Enums;
using System.Text.Json;

namespace MoveLens.Infrastructure.Entertainment.Configurations;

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
        builder.Property(p => p.Address).HasMaxLength(500);
        builder.Property(p => p.EntryFeeEgp).HasColumnType("decimal(8,2)").HasDefaultValue(0m);
        builder.Property(p => p.DiscountPercent);
        builder.Property(p => p.VisitorsCount).HasDefaultValue(0);
        builder.Property(p => p.AvailableDays).HasMaxLength(100).HasDefaultValue("Available Daily");
        builder.Property(p => p.OpeningHours).HasMaxLength(200);
        builder.Property(p => p.PhoneNumber).HasMaxLength(20);
        builder.Property(p => p.AverageRating).HasColumnType("decimal(3,2)").HasDefaultValue(0.0);
        builder.Property(p => p.RatingCount).HasDefaultValue(0);
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.CreatedAtUtc).IsRequired();
        builder.Property(p => p.LastModifiedUtc).IsRequired();
        builder.Property(p => p.CreatedBy).HasMaxLength(100);
        builder.Property(p => p.LastModifiedBy).HasMaxLength(100);

        // JSON columns
        builder.PrimitiveCollection(p => p.Moods)
            .HasColumnType("nvarchar(200)");

        builder.PrimitiveCollection(p => p.PhotoUrls)
            .HasColumnType("nvarchar(2000)");

        builder.PrimitiveCollection(p => p.Tags)
            .HasColumnType("nvarchar(500)");

        builder.PrimitiveCollection(p => p.Facilities)
            .HasColumnType("nvarchar(1000)");

        builder.HasIndex(p => new { p.GovernorateId, p.Category });
        builder.HasIndex(p => p.AverageRating);
        builder.Ignore(p => p.DomainEvents);
    }
}
