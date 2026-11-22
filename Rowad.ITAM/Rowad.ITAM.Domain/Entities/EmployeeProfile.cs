using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class EmployeeProfile:BaseEntity<int>
    {

    public string UserId { get; set; } = string.Empty;

    public string EmployeeNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? JobTitle { get; set; }

    public int DepartmentId { get; set; }

    public int? ManagerId { get; set; }

    public DateTime? HireDate { get; set; }

    // Navigation Properties

    public ApplicationUser User { get; set; } = null!;

    public Department Department { get; set; } = null!;

    public EmployeeProfile? Manager { get; set; }

    public ICollection<EmployeeProfile> Subordinates { get; set; }
        = new List<EmployeeProfile>();

    public ICollection<AssetRequest> AssetRequests { get; set; }
        = new List<AssetRequest>();

    public ICollection<AssetAssignment> AssetAssignments { get; set; }
        = new List<AssetAssignment>();
}
}
