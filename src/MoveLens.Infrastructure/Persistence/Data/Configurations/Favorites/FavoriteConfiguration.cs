using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoveLens.Domain.Favorites.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Infrastructure.Persistence.Data.Configurations.Favorites
{
    public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {

            builder.ToTable("Favorites");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.UserId)
                .IsRequired();

            builder.Property(f => f.ItemId)
                .IsRequired();

            builder.Property(f => f.Type)
                .IsRequired();
             
            builder.HasIndex(f => new { f.UserId, f.ItemId })
                .IsUnique(); // دا يباشا ال  None Clustered Index


        }
    }
}