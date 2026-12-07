using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee;
using Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.RestoreEmployee
{
    public class RestoreEmployeeHandler (IApplicationDbContext _context, UserManager<ApplicationUser> _userManager, ICurrentUserService _currentUser) : IRequestHandler<RestoreEmployeeCommand, ResultT<RestoreEmployeeResponse>>
    {
        public async Task<ResultT<RestoreEmployeeResponse>> Handle(RestoreEmployeeCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<RestoreEmployeeResponse>.Failure("User Is Not Authorized", ErrorType.Unauthorized);
            }

            var emp = await _context.EmployeeProfile.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (emp == null)
            {
                return ResultT<RestoreEmployeeResponse>.Failure("Employee Is Not Found", ErrorType.NotFound);
            }

            if (!emp.IsDeleted)
            {
                return ResultT<RestoreEmployeeResponse>.Failure("Employee Is Already Exist", ErrorType.Conflict);
            }

            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == emp.DepartmentId,cancellationToken);

            if (department == null || !department.IsActive)
            {
                return ResultT<RestoreEmployeeResponse>.Failure("Cannot restore employee because the department is not active.",ErrorType.Conflict);
            }

            var user = await _userManager.FindByIdAsync(emp.UserId);

            if (user == null)
            {
                return ResultT<RestoreEmployeeResponse>.Failure("User Is Not Found", ErrorType.NotFound);
            }

            if (user.IsActive)
            {
                return ResultT<RestoreEmployeeResponse>.Failure("User Is Active Already .", ErrorType.Conflict);
            }

            emp.IsDeleted = false;
            emp.UpdatedBy = userId;
            emp.UpdatedAt = DateTime.UtcNow;

            user.IsActive = true;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                return ResultT<RestoreEmployeeResponse>.Failure(errors, ErrorType.Failure);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var response = new RestoreEmployeeResponse(
                           emp.Id,
                           emp.User.FullName,
                           emp.User.Email ?? "N/A",
                           emp.User.PhoneNumber ?? "N/A",
                           emp.EmployeeNumber,
                           emp.JobTitle ?? "N/A",
                           emp.HireDate,
                           emp.DepartmentId,
                           emp.IsDeleted,
                           emp.User.IsActive,
                           emp.ManagerId);

            return ResultT<RestoreEmployeeResponse>.Success(response);

        }
    }
}

