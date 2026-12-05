using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.UpdateDepartment
{
    public record UpdateDepartmentRequest(string? Name,
    string? Code,
    string? Description,
    bool? IsActive);
   
}
