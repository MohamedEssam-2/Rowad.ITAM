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
    public class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
        {
            builder.ToTable("MaintenanceRecords");
            builder.ConfigureBaseEntity<MaintenanceRecord, int>();

            builder.Property(m => m.ReportedById)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(m => m.IssueDescription)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(m => m.MaintenanceType)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(m => m.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(m => m.MaintenanceDate).HasColumnType("datetime2");
            builder.Property(m => m.CompletedAt).HasColumnType("datetime2");

            builder.Property(m => m.Cost).HasPrecision(18, 2);

            builder.Property(m => m.TechnicianName).HasMaxLength(150);
            builder.Property(m => m.Notes).HasMaxLength(2000);

            builder.HasIndex(m => m.AssetId);
            builder.HasIndex(m => m.Status);
            builder.HasIndex(m => m.MaintenanceDate);
            builder.HasIndex(m => m.ReportedById);
        }
    }
}
