using MediatR;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment
{
    public record CreateDepartmentCommand(string Name , string Code , string Description , bool IsActive) : IRequest<ResultT<DepartmentResponse>>
    {
    }
}
