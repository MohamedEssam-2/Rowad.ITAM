
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetDeletedDepartment
{
    public class GetDeletedDepartmentHandler(IApplicationDbContext _context,ICurrentUserService _currentUserService,UserManager<ApplicationUser> _userManager) : IRequestHandler<GetDeletedDepartmentQuery, ResultT<PaginatedList<DepartmentResponse>>>
    {
        public async Task<ResultT<PaginatedList<DepartmentResponse>>> Handle(GetDeletedDepartmentQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<PaginatedList<DepartmentResponse>>.Failure("User is not authorized.",ErrorType.Unauthorized);
            }

            var query = _context.Departments
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(d =>d.Name.Contains(search) || d.Code.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var departments = await query
                .OrderBy(d => d.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(d => new DepartmentResponse(
                    d.Id,
                    d.Name,
                    d.Code,
                    d.Description ?? "No Description",
                    d.IsActive,
                    d.IsDeleted
                ))
                .ToListAsync(cancellationToken);

            var response = new PaginatedList<DepartmentResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = departments
            };

            return ResultT<PaginatedList<DepartmentResponse>>.Success(response);
        }
    }
}
