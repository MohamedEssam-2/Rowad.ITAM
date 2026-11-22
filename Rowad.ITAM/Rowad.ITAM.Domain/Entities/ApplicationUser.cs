using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public EmployeeProfile? EmployeeProfile { get; set; }

        // Requests reviewed by this user
        public ICollection<AssetRequest> ReviewedRequests { get; set; } = new List<AssetRequest>();

        // Assignments performed by this user
        public ICollection<AssetAssignment> PerformedAssignments { get; set; } = new List<AssetAssignment>();

        // Maintenance records reported by this user
        public ICollection<MaintenanceRecord> ReportedMaintenanceRecords { get; set; }= new List<MaintenanceRecord>();

    }
}
