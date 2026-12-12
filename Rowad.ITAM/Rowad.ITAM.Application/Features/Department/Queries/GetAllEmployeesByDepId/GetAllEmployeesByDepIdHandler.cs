
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId
{
    public class GetAllEmployeesByDepIdHandler(IApplicationDbContext _context,ICurrentUserService _currentUser,UserManager<ApplicationUser> _userManager)
        : IRequestHandler<GetAllEmployeesByDepIdQuery,ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>>
    {
        public async Task<ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>> Handle(GetAllEmployeesByDepIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure("User not found.", ErrorType.NotFound);
            }

            var roles = await _userManager.GetRolesAsync(user);

            // Check department
            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == request.Id, cancellationToken);

            if (!departmentExists)
            {
                return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure("Department Not Found or Deleted.", ErrorType.NotFound);
            }

            // Base employee query
            var query = _context.EmployeeProfile
                .AsNoTracking()
                .Where(e => e.DepartmentId == request.Id);

            // Manager access restriction
            if (roles.Contains("Manager") && !roles.Contains("Admin") && !roles.Contains("ITstaff"))
            {
                var managerId = await _context.EmployeeProfile
                    .Where(e => e.UserId == userId)
                    .Select(e => (int?)e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (managerId == null)
                {
                    return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>.Failure("Manager profile not found.", ErrorType.NotFound);
                }

                query = query.Where(e => e.ManagerId == managerId);
            }

            // Count after authorization filtering
            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(e => new GetAllEmployeesByDepIdResponse(
                    e.User.FullName,
                    e.User.IsActive,
                    e.UserId,
                    e.EmployeeNumber,
                    e.JobTitle ?? "N/A",
                    e.IsDeleted,
                    e.HireDate
                ))
                .ToListAsync(cancellationToken);

            var response = new PaginatedList<GetAllEmployeesByDepIdResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = employees
            };

            return ResultT<PaginatedList<GetAllEmployeesByDepIdResponse>>
                .Success(response);
        }
    }
}
