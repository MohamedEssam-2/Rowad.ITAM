using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class MaintenanceRecord : BaseEntity<int>
    {
        public int AssetId { get; set; }

        // User who reported the maintenance issue
        public string ReportedById { get; set; } = string.Empty;

        public string IssueDescription { get; set; } = string.Empty;

        public MaintenanceType MaintenanceType { get; set; }

        public MaintenanceStatus Status { get; set; }
            = MaintenanceStatus.Pending;

        public DateTime MaintenanceDate { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        public decimal? Cost { get; set; }

        public string? TechnicianName { get; set; }

        public string? Notes { get; set; }

        // Navigation Properties

        public Asset Asset { get; set; } = null!;

        public ApplicationUser ReportedBy { get; set; } = null!;
    }
}

