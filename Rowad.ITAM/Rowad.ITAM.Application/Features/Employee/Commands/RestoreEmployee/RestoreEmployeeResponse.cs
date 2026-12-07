using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.RestoreEmployee
{
    public record RestoreEmployeeResponse
        (int Id,
        string Fullname,
        string Email,
        string Phonenumber,
        string EmplyeeNumber,
        string JobTitle,
        DateTime? HireDate,
        int DepartmentId,
        bool IsDeleted,
        bool IsActive,
        int? ManagerId);
    
}
