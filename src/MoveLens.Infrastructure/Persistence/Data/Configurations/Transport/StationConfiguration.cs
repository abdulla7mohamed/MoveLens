using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Transport;

public sealed class StationConfiguration : IEntityTypeConfiguration<Station>
{
    public void Configure(EntityTypeBuilder<Station> builder)
    {
        builder.ToTable("Stations");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Latitude).IsRequired();
        builder.Property(s => s.Longitude).IsRequired();
        builder.Property(s => s.PopularityScore).HasDefaultValue(0);
        builder.Property(s => s.IsActive).HasDefaultValue(true);
        builder.Property(s => s.CreatedAtUtc).IsRequired();
        builder.Property(s => s.LastModifiedUtc).IsRequired();
        builder.Property(s => s.CreatedBy).HasMaxLength(100);
        builder.Property(s => s.LastModifiedBy).HasMaxLength(100);

        builder.HasOne(s => s.Governorate)
            .WithMany()
            .HasForeignKey(s => s.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.GovernorateId, s.Name }).IsUnique();
        builder.Ignore(s => s.DomainEvents);
    }
}

