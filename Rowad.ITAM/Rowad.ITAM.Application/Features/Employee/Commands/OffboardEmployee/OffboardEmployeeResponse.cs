using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee
{
    public record OffboardEmployeeResponse(
        int Id,
        string EmplyeeNumber,
        string JobTitle,
        DateTime? HireDate,
        int DepartmentId,
        bool IsDeleted,
        int? ManagerId)
    {
    }
}
