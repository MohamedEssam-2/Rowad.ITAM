using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Department.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId
{
    public record GetAllEmployeesByDepIdQuery(int Id , int PageIndex = 1 , int PageSize = 5) : IRequest<ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>>;
    
}
