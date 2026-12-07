using MediatR;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetEmployeeById
{
    public record GetEmployeeByIdQuery (int Id) : IRequest<ResultT<EmployeeResponse>>
    {
    }
}
