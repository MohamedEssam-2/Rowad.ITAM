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
    internal class AssetAssignmentConfiguration:IEntityTypeConfiguration<AssetAssignment>
    {
        public void Configure(EntityTypeBuilder<AssetAssignment> builder)
        {
            builder.ToTable("AssetAssignments");
            builder.ConfigureBaseEntity<AssetAssignment, int>();

            builder.Property(a => a.AssignedById)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(a => a.AssignedAt)
                .HasColumnType("datetime2");

            builder.Property(a => a.ReturnedAt)
                .HasColumnType("datetime2");

            builder.Property(a => a.ConditionAtAssignment)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(a => a.ConditionAtReturn)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(a => a.AssignmentNotes).HasMaxLength(1000);
            builder.Property(a => a.ReturnNotes).HasMaxLength(1000);


            builder.HasIndex(a => a.EmployeeId);
            builder.HasIndex(a => a.DepartmentId);
            builder.HasIndex(a => a.RequestId);
            builder.HasIndex(a => a.AssignedById);

            builder.HasIndex(a => a.AssetId)
              .IsUnique()
              .HasFilter("[ReturnedAt] IS NULL");

        }
    }
}
