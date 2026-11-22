using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class Department : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<EmployeeProfile> Employees { get; set; }= new List<EmployeeProfile>();

        public ICollection<AssetAssignment> AssetAssignments { get; set; }= new List<AssetAssignment>();
    }
}
