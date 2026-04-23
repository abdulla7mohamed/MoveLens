using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Transport.Entities;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Transport;

public sealed class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        builder.ToTable("Governorates");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).ValueGeneratedNever();
        builder.Property(g => g.Name).IsRequired().HasMaxLength(100);
        builder.Property(g => g.IsActive).HasDefaultValue(true);
        builder.HasIndex(g => g.Name).IsUnique();
        builder.Ignore(g => g.DomainEvents);
    }
}

