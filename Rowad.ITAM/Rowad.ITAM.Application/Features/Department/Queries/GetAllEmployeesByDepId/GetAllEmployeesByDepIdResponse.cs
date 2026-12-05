using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId
{
    public record GetAllEmployeesByDepIdResponse(
    string FullName ,
    bool IsActive ,
    string UserId ,
    string EmployeeNumber,
    string JobTitle,     
    bool IsDeleted,
    DateTime? HireDate);
 
}
