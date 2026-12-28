using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rowad.ITAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Infrastructure.Database.Configurations
{
    internal class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {
        public void Configure(EntityTypeBuilder<Asset> builder)
        {
            builder.ToTable("Assets");

           builder.ConfigureBaseEntity<Asset, int>();


            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Description)
                .HasMaxLength(500);

            builder.Property(a => a.SerialNumber).HasMaxLength(100);

            builder.Property(a => a.PurchaseDate).HasColumnType("date");
            builder.Property(a => a.WarrantyExpiryDate).HasColumnType("date");

            builder.Property(a => a.Model).HasMaxLength(100);
            builder.Property(a => a.Brand).HasMaxLength(100);
            builder.Property(a => a.Description).HasMaxLength(1000);

            builder.Property(a => a.PurchasePrice)
            .HasPrecision(18, 2);

            builder.Property(a => a.Condition)
           .HasConversion<string>()
           .HasMaxLength(30)
           .IsRequired();

            builder.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.HasIndex(a => a.AssetTag)
           .IsUnique()
           .HasFilter("[IsDeleted] = 0");


            builder.HasIndex(a => a.SerialNumber)
               .IsUnique()
               .HasFilter("[SerialNumber] IS NOT NULL AND [IsDeleted] = 0");


            builder.HasIndex(a => a.Status);
            builder.HasIndex(a => a.CategoryId);
            builder.HasIndex(a => a.WarrantyExpiryDate);

            builder.HasMany(a => a.Assignments)
                 .WithOne(x => x.Asset)
                 .HasForeignKey(x => x.AssetId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.MaintenanceRecords)
                .WithOne(m => m.Asset)
                .HasForeignKey(m => m.AssetId)
                .OnDelete(DeleteBehavior.Restrict);






        }
    }
}
