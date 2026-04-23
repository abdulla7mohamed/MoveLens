using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Transport;

public sealed class TransportRouteConfiguration : IEntityTypeConfiguration<TransportRoute>
{
    public void Configure(EntityTypeBuilder<TransportRoute> builder)
    {
        builder.ToTable("TransportRoutes");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.TransportType).IsRequired();
        builder.Property(r => r.DurationMinutes).IsRequired();
        builder.Property(r => r.OfficialFareEgp).HasColumnType("decimal(8,2)");
        builder.Property(r => r.IsActive).HasDefaultValue(true);
        builder.Property(r => r.CreatedAtUtc).IsRequired();
        builder.Property(r => r.LastModifiedUtc).IsRequired();
        builder.Property(r => r.CreatedBy).HasMaxLength(100);
        builder.Property(r => r.LastModifiedBy).HasMaxLength(100);

        builder.HasOne(r => r.FromStation)
            .WithMany()
            .HasForeignKey(r => r.FromStationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ToStation)
            .WithMany()
            .HasForeignKey(r => r.ToStationId)
            .OnDelete(DeleteBehavior.Restrict);

                builder.Property(r => r.WaitingTimeMinutes)
                    .HasDefaultValue(0);

        builder.HasIndex(r => new { r.FromStationId, r.ToStationId, r.TransportType });
        builder.Ignore(r => r.DomainEvents);
    }
}

