
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetEmployeeById
{
    public class GetEmployeeByIdHandler(IApplicationDbContext _context,ICurrentUserService _currentUser,UserManager<ApplicationUser> _userManager)
        : IRequestHandler<GetEmployeeByIdQuery, ResultT<EmployeeResponse>>
    {
        public async Task<ResultT<EmployeeResponse>> Handle(GetEmployeeByIdQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<EmployeeResponse>.Failure("User is not authorized.",ErrorType.Unauthorized);
            }

            var currentUser = await _userManager.FindByIdAsync(userId);

            if (currentUser == null)
            {
                return ResultT<EmployeeResponse>.Failure("User not found.",ErrorType.Unauthorized);
            }

            var roles = await _userManager.GetRolesAsync(currentUser);

            var query = _context.EmployeeProfile
                .AsNoTracking()
                .Where(e => e.Id == request.Id);

            // Manager can only access his subordinates
            if (roles.Contains("Manager") &&!roles.Contains("Admin") && !roles.Contains("ITstaff"))
            {
                var managerId = await _context.EmployeeProfile
                    .Where(e => e.UserId == userId)
                    .Select(e => (int?)e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (managerId == null)
                {
                    return ResultT<EmployeeResponse>.Failure("Manager profile not found.",ErrorType.NotFound);
                }

                query = query.Where(e => e.ManagerId == managerId);
            }

            var emp = await query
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
                .FirstOrDefaultAsync(cancellationToken);

            if (emp == null)
            {
                return ResultT<EmployeeResponse>.Failure( "Employee Not Found.",ErrorType.NotFound);
            }

            var departmentName = await _context.Departments
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => d.Id == emp.DepartmentId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync(cancellationToken);

            var response = new EmployeeResponse(
                emp.FullName,
                emp.Email ?? "N/A",
                emp.EmailConfirmed,
                emp.Id,
                emp.PhoneNumber,
                emp.EmployeeNumber ?? "N/A",
                emp.JobTitle ?? "N/A",
                emp.DepartmentId,
                departmentName ?? "N/A",
                emp.HireDate,
                emp.ManagerId,
                emp.IsDeleted,
                emp.IsActive,
                emp.CreatedBy ?? "N/A"
            );

            return ResultT<EmployeeResponse>.Success(response);
        }
    }
}
