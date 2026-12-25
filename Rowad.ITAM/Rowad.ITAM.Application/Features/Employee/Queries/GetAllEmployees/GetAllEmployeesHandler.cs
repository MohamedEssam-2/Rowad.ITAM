
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees
{
    public class GetAllEmployeesHandler(IApplicationDbContext _context, ICurrentUserService _currentUserService,
    UserManager<ApplicationUser> _userManager): IRequestHandler<GetAllEmployeesQuery, ResultT<PaginatedList<EmployeeResponse>>>
    {
        public async Task<ResultT<PaginatedList<EmployeeResponse>>> Handle(GetAllEmployeesQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return ResultT<PaginatedList<EmployeeResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return ResultT<PaginatedList<EmployeeResponse>>.Failure("User is not authorized.", ErrorType.NotFound);
            }

            var query = _context.EmployeeProfile.AsNoTracking();


            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Manager") &&!roles.Contains("Admin") &&!roles.Contains("ITstaff"))
            {
                var managerId = await _context.EmployeeProfile
                    .Where(e => e.UserId == userId)
                    .Select(e => (int?)e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (managerId == null)
                {
                    return ResultT<PaginatedList<EmployeeResponse>>.Failure("User is not authorized.", ErrorType.NotFound);
                }

                query = query.Where(e => e.ManagerId == managerId);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();

                query = query.Where(e =>
                    e.User.FullName.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(e => new
                {
                    e.User.FullName,
                    e.User.Email,
                    e.User.EmailConfirmed,
                    e.Id,
                    e.User.PhoneNumber,
                    e.EmployeeNumber,
                    e.JobTitle,
                    e.DepartmentId,
                    e.HireDate,
                    e.ManagerId,
                    e.IsDeleted,
                    e.User.IsActive,
                    e.CreatedBy
                })
                .ToListAsync(cancellationToken);

            // Get department names, including soft-deleted departments
            var departmentIds = employees
                .Select(e => e.DepartmentId)
                .Distinct()
                .ToList();

            var departments = await _context.Departments
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => departmentIds.Contains(d.Id))
                .Select(d => new
                {
                    d.Id,
                    d.Name
                })
                .ToDictionaryAsync(d => d.Id, d => d.Name, cancellationToken);

            var employeeResponses = employees.Select(e =>
                new EmployeeResponse(
                    e.FullName,
                    e.Email ?? "N/A",
                    e.EmailConfirmed,
                    e.Id,
                    e.PhoneNumber,
                    e.EmployeeNumber ?? "N/A",
                    e.JobTitle ?? "N/A",
                    e.DepartmentId,
                    departments.GetValueOrDefault(e.DepartmentId) ?? "N/A",
                    e.HireDate,
                    e.ManagerId,
                    e.IsDeleted,
                    e.IsActive,
                    e.CreatedBy ?? "N/A"
                )).ToList();

            var response = new PaginatedList<EmployeeResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = employeeResponses
            };

            return ResultT<PaginatedList<EmployeeResponse>>.Success(response);
        }
    }
}
