using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Shared
{ 
    public record DepartmentResponse(
        int Id,
        string Name,
        string Code,
        string Description,
        bool IsActive,
        bool IsDeleted
        );
    
}
