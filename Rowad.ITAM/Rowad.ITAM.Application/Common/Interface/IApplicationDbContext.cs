using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Rowad.ITAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Comman.Interface
{
    public interface IApplicationDbContext
    {
        //public DbSet<ApplicationUser> ApplicationUsers { get; }
        public DbSet<EmployeeProfile> EmployeeProfile { get; }
        public DbSet<Department> Departments { get; }
        public DbSet<AssetCategory> AssetCategories { get; }
        public DbSet<Asset> Assets { get; }
        public DbSet<AssetRequest> AssetRequests { get; }
        public DbSet<AssetAssignment> AssetAssignments { get; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; }
       public DbSet<RefreshToken> RefreshTokens { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    }
}
