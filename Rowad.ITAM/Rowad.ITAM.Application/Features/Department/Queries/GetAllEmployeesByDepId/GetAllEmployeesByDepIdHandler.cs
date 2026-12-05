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

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId
{
    public class GetAllEmployeesByDepIdHandler( IApplicationDbContext _context) : IRequestHandler<GetAllEmployeesByDepIdQuery, ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>>
    {
        public async Task<ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>> Handle(GetAllEmployeesByDepIdQuery request, CancellationToken cancellationToken)
        {
            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == request.Id, cancellationToken);

            if (!departmentExists)
            {
                return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure("Department Not Found or Deleted.",ErrorType.NotFound);
            }


            var query = _context.EmployeeProfile
                 .AsNoTracking()
                 .Where(e => e.DepartmentId == request.Id);

            var TotalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(e => new GetAllEmployeesByDepIdResponse(
                    e.User.FullName,
                    e.User.IsActive,
                    e.UserId,
                    e.EmployeeNumber,
                    e.JobTitle ??"N/A",
                    e.IsDeleted,
                    e.HireDate
                ))
                .ToListAsync(cancellationToken);

            if (employees == null)
            {
                return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure($"Cant Find Employees In This Department : {request.Id} .", ErrorType.NotFound);
            }

            var response = new PaginatedList<GetAllEmployeesByDepIdResponse>
            {
                TotalCount=TotalCount,
                PageIndex=request.PageIndex,
                PageSize=request.PageSize,
                Data =employees
            };

            return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Success(response);


        }
    }
}
