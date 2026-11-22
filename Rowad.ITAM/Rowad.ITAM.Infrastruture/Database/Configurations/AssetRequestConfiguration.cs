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
    public class AssetRequestConfiguration : IEntityTypeConfiguration<AssetRequest>
    {
        public void Configure(EntityTypeBuilder<AssetRequest> builder)
        {

            builder.ToTable("AssetRequests");
           builder.ConfigureBaseEntity<AssetRequest, int>();

            builder.Property(r => r.Reason)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(r => r.Notes).HasMaxLength(2000);
            builder.Property(r => r.ReviewComment).HasMaxLength(1000);

            builder.Property(r => r.ReviewedById).HasMaxLength(450);

            builder.Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(r => r.RequestDate)
                .HasColumnType("datetime2");

            builder.Property(r => r.ReviewedAt)
                .HasColumnType("datetime2");

            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.EmployeeId);
            builder.HasIndex(r => r.CategoryId);
            builder.HasIndex(r => r.ReviewedById);

            builder.HasMany(r => r.Assignments)
            .WithOne(a => a.Request)
            .HasForeignKey(a => a.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
