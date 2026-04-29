using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Notifications.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Notifications
{
    public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id).ValueGeneratedNever();
            builder.Property(n => n.UserId).IsRequired();
            builder.Property(n => n.Type).IsRequired();
            builder.Property(n => n.Title).IsRequired().HasMaxLength(100);
            builder.Property(n => n.Body).IsRequired().HasMaxLength(500);
            builder.Property(n => n.ReferenceId);
            builder.Property(n => n.IsRead).HasDefaultValue(false);
            builder.Property(n => n.CreatedAt).IsRequired();

            builder.HasIndex(n => new { n.UserId, n.IsRead });
            builder.HasIndex(n => n.CreatedAt);
            builder.Ignore(n => n.DomainEvents);
        }
    }
}
