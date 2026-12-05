using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Department.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllDepartment
{
    public class GetAllDepartmentHandler (IApplicationDbContext _context) : IRequestHandler<GetAllDepartmentQuery, ResultT<PaginatedList<DepatmentQueryResponse>>>
    {
        public async Task<ResultT<PaginatedList<DepatmentQueryResponse>>> Handle(GetAllDepartmentQuery request, CancellationToken cancellationToken)
        {
            var query =  _context.Departments.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(d => d.Name.Contains(search));
            }
            
            var TotalCount =await query.CountAsync(cancellationToken);

            var departments =await query.OrderBy(d => d.Id)
                             .Where(d=>d.IsActive)
                             .Skip((request.PageIndex - 1) * request.PageSize)
                             .Take(request.PageSize)
                             .Select(d => new DepatmentQueryResponse(
                                 d.Id,
                                 d.Name,
                                 d.Code,
                                 d.Description ?? "No Description",
                                 d.IsActive
                                 ))
                             .ToListAsync(cancellationToken);

            

            var response = new PaginatedList<DepatmentQueryResponse>
            {
                TotalCount=TotalCount,
                PageIndex=request.PageIndex,
                PageSize=request.PageSize,
                Data=departments,
            };

            return ResultT<PaginatedList<DepatmentQueryResponse>>.Success(response);

        }
    }
}
