using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetDeletedEmployees
{
    public record GetDeletedEmployeesQuery(
     int PageIndex = 1,
     int PageSize = 10,
     string? Search = null
 ) : IRequest<ResultT<PaginatedList<EmployeeResponse>>>;
}
