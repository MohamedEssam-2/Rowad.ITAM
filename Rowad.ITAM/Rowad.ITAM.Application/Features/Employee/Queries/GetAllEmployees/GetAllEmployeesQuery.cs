using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees
{
    public record GetAllEmployeesQuery (int PageIndex = 1  , int PageSize = 5  , string? Search = null) : IRequest<ResultT<PaginatedList<EmployeeResponse>>>
    {
    }
}
