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
    internal class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

            builder.Property(u => u.FullName).IsRequired().HasMaxLength(2000);

            // 1 : 0..1
            builder.HasOne(u => u.EmployeeProfile)
                .WithOne(e => e.User)
                .HasForeignKey<EmployeeProfile>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.ReviewedRequests)
                .WithOne(r => r.ReviewedBy)
                .HasForeignKey(r => r.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.PerformedAssignments)
                .WithOne(a => a.AssignedBy)
                .HasForeignKey(a => a.AssignedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.ReportedMaintenanceRecords)
                .WithOne(m => m.ReportedBy)
                .HasForeignKey(m => m.ReportedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
