using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee
{
    public record UpdateEmployeeResponse
        (   
        int Id ,
        string EmplyeeNumber,
        string JobTitle,
        DateTime? HireDate,
        int DepartmentId,
        bool IsDeleted,
        int? ManagerId);
}
