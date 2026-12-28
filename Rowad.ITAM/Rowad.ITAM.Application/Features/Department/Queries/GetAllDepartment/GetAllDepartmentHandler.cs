
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllDepartment
{
    public class GetAllDepartmentHandler(
        IApplicationDbContext _context,
        ICurrentUserService _currentUserService,
        UserManager<ApplicationUser> _userManager)
        : IRequestHandler<GetAllDepartmentQuery, ResultT<PaginatedList<DepartmentResponse>>>
    {
        public async Task<ResultT<PaginatedList<DepartmentResponse>>> Handle(GetAllDepartmentQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return ResultT<PaginatedList<DepartmentResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return ResultT<PaginatedList<DepartmentResponse>>.Failure("User not found.", ErrorType.NotFound);
            }

            var roles = await _userManager.GetRolesAsync(user);

            var query = _context.Departments
                .AsNoTracking();

            // Manager can only see departments that contain their direct employees.
            if (roles.Contains("Manager") &&!roles.Contains("Admin") &&!roles.Contains("ITStaff"))
            {
                var managerId = await _context.EmployeeProfile
                    .Where(e => e.UserId == userId)
                    .Select(e => (int?)e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (managerId == null)
                {
                    return ResultT<PaginatedList<DepartmentResponse>>.Failure("Manager profile not found.", ErrorType.NotFound);
                }

                query = query.Where(d =>d.Employees.Any(e => e.ManagerId == managerId));
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(d =>d.Name.Contains(search) || d.Code.Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.IsActive.Value);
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
