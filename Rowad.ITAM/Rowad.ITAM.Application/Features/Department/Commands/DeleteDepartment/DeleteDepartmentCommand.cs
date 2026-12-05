using MediatR;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.DeleteDepartment
{
    public record DeleteDepartmentCommand(int Id) : IRequest<ResultT<DepartmentResponse>>
    {
    }
}
