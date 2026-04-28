using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Restaurants.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Restaurants
{
    public sealed class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
    {
        public void Configure(EntityTypeBuilder<Restaurant> builder)
        {
            builder.ToTable("Restaurants");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).ValueGeneratedNever();

            builder.Property(r => r.GovernorateId).IsRequired();
            builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Description).IsRequired().HasMaxLength(2000);
            builder.Property(r => r.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(r => r.Latitude).IsRequired();
            builder.Property(r => r.Longitude).IsRequired();
            builder.Property(r => r.Address).HasMaxLength(500);
            builder.Property(r => r.OpeningHours).HasMaxLength(200);
            builder.Property(r => r.AverageRating)
                .HasColumnType("decimal(3,2)").HasDefaultValue(0.0);
            builder.Property(r => r.RatingCount).HasDefaultValue(0);
            builder.Property(r => r.IsActive).HasDefaultValue(true);
            builder.Property(r => r.CreatedAtUtc).IsRequired();
            builder.Property(r => r.LastModifiedUtc).IsRequired();
            builder.Property(r => r.CreatedBy).HasMaxLength(100);
            builder.Property(r => r.LastModifiedBy).HasMaxLength(100);

            builder.Property(r => r.PhotoUrls)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(
                        v, (JsonSerializerOptions?)null)!)
                .HasColumnType("nvarchar(2000)");

            builder.Property(r => r.Offers)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<RestaurantOffer>>(
                        v, (JsonSerializerOptions?)null)!)
                .HasColumnType("nvarchar(max)");

            builder.HasIndex(r => r.GovernorateId);
            builder.HasIndex(r => r.AverageRating);
            builder.Ignore(r => r.DomainEvents);
        }
    }
}
