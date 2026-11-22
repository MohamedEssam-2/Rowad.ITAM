using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{

    public class AssetRequest:BaseEntity<int>
    {
        public int EmployeeId { get; set; }

        public int CategoryId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public AssetRequestStatus Status { get; set; }
            = AssetRequestStatus.Pending;

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        // Reviewer is an ApplicationUser, not EmployeeProfile
        public string? ReviewedById { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? ReviewComment { get; set; }

        // Navigation Properties

        public EmployeeProfile Employee { get; set; } = null!;

        public AssetCategory Category { get; set; } = null!;

        public ApplicationUser? ReviewedBy { get; set; }

        public ICollection<AssetAssignment> Assignments { get; set; }= new List<AssetAssignment>();
    }
}
