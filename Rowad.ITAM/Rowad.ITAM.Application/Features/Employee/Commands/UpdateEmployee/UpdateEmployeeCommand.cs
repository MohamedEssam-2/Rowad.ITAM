using MediatR;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee
{
    public record UpdateEmployeeCommand (
        int Id,
        string? EmplyeeNumber,
        string? JobTitle,
        DateTime? HireDate,
        int? DepartmentId,
        int? ManagerId,
        bool RemoveManager = false) : IRequest<ResultT<UpdateEmployeeResponse>>

    {
    }
}
