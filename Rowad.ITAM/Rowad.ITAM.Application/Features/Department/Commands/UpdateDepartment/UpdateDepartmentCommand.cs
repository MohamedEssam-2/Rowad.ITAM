using MediatR;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.UpdateDepartment
{
    public record UpdateDepartmentCommand (int Id , string? Name , string? Code , string? Description , bool? IsActive) : IRequest<ResultT<DepartmentResponse>>
    {
    }
}
