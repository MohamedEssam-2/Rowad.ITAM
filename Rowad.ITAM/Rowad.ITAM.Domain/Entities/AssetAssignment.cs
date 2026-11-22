using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class AssetAssignment:BaseEntity<int>
    {

        public int AssetId { get; set; }

        // Assignment recipient: Employee OR Department
        public int? EmployeeId { get; set; }

        public int? DepartmentId { get; set; }

        // User who performed the assignment
        public string AssignedById { get; set; } = string.Empty;

        // Optional: assignment may come from an approved request
        public int? RequestId { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReturnedAt { get; set; }

        public AssetCondition ConditionAtAssignment { get; set; }
            = AssetCondition.Good;

        public AssetCondition? ConditionAtReturn { get; set; }

        public string? AssignmentNotes { get; set; }

        public string? ReturnNotes { get; set; }

        // Navigation Properties

        public Asset Asset { get; set; } = null!;

        public EmployeeProfile? Employee { get; set; }

        public Department? Department { get; set; }

        public ApplicationUser AssignedBy { get; set; } = null!;

        public AssetRequest? Request { get; set; }
    }
}
