using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Complaints.Entities;
using MoveLens.Domain.Complaints.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Complaints
{
    public sealed class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
    {
        public void Configure(EntityTypeBuilder<Complaint> builder)
        {
            builder.ToTable("Complaints");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.UserId).IsRequired();
            builder.Property(c => c.RouteId);   
            builder.Property(c => c.Type).IsRequired();
            builder.Property(c => c.Status).IsRequired().HasDefaultValue(ComplaintStatus.Pending);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(1000);
            builder.Property(c => c.AdminNote).HasMaxLength(500);

            builder.Property(c => c.CreatedAtUtc).IsRequired();
            builder.Property(c => c.LastModifiedUtc).IsRequired();
            builder.Property(c => c.CreatedBy).HasMaxLength(100);
            builder.Property(c => c.LastModifiedBy).HasMaxLength(100);

            builder.HasIndex(c => c.UserId);
            builder.HasIndex(c => c.Status);
            builder.Ignore(c => c.DomainEvents);
        }
    }



}
