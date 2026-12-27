
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeHandler(IApplicationDbContext _context,ICurrentUserService _currentUser ,UserManager<ApplicationUser> _userManager)
        : IRequestHandler<UpdateEmployeeCommand, ResultT<UpdateEmployeeResponse>>
    {
        public async Task<ResultT<UpdateEmployeeResponse>> Handle(UpdateEmployeeCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<UpdateEmployeeResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var emp = await _context.EmployeeProfile.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (emp is null)
            {
                return ResultT<UpdateEmployeeResponse>.Failure("Employee profile not found.", ErrorType.NotFound);
            }
            var departmentIsActive = await _context.Departments.AnyAsync(d => d.Id == emp.DepartmentId && d.IsActive,cancellationToken);

            if (!departmentIsActive)
            {
                return ResultT<UpdateEmployeeResponse>.Failure("Cannot update an employee assigned to an inactive department.",ErrorType.Validation);
            }

            if (request.EmplyeeNumber is not null)
            {
                var employeeNumberExists = await _context.EmployeeProfile
                    .IgnoreQueryFilters()
                    .AnyAsync(e => e.EmployeeNumber == request.EmplyeeNumber && e.Id != emp.Id, cancellationToken);

                if (employeeNumberExists)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Employee number already exists.", ErrorType.Conflict);
                }

                emp.EmployeeNumber = request.EmplyeeNumber;
            }

            if (request.JobTitle is not null)
            {
                emp.JobTitle = request.JobTitle;
            }

            if (request.HireDate is not null)
            {
                emp.HireDate = request.HireDate.Value;
            }

            if (request.DepartmentId is not null)
            {
                var departmentExists = await _context.Departments
                    .AnyAsync(d => d.Id == request.DepartmentId.Value && d.IsActive, cancellationToken);

                if (!departmentExists)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Department not found or inactive.", ErrorType.NotFound);
                }

                emp.DepartmentId = request.DepartmentId.Value;
            }

            if (request.RemoveManager)
            {
                emp.ManagerId = null;
            }

            if (request.RemoveManager && request.ManagerId.HasValue)
            {
                return ResultT<UpdateEmployeeResponse>.Failure("Cannot assign and remove a manager at the same time.",ErrorType.Validation);
            }

            else if (request.ManagerId.HasValue)
            {
                if (request.ManagerId.Value == emp.Id)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("An employee cannot be their own manager.", ErrorType.Validation);
                }

                var manager = await _context.EmployeeProfile
                    .Include(e => e.User)
                    .FirstOrDefaultAsync( e => e.Id == request.ManagerId.Value, cancellationToken);

                if (manager is null)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Manager not found.", ErrorType.NotFound);
                }

                if (!manager.User.IsActive)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Manager account is inactive.", ErrorType.Validation);
                }

                if (!await _userManager.IsInRoleAsync(manager.User, "Manager"))
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Selected employee is not a manager.",ErrorType.Validation);
                }

                // Prevent circular management hierarchy
                var visited = new HashSet<int> { emp.Id };

                int? currentManagerId = manager.Id;

                while (currentManagerId.HasValue)
                {
                    if (!visited.Add(currentManagerId.Value))
                    {
                        return ResultT<UpdateEmployeeResponse>.Failure("Circular management hierarchy is not allowed.",ErrorType.Validation);
                    }

                    currentManagerId = await _context.EmployeeProfile
                        .IgnoreQueryFilters()
                        .Where(e => e.Id == currentManagerId.Value)
                        .Select(e => e.ManagerId)
                        .FirstOrDefaultAsync(cancellationToken);
                }

                emp.ManagerId = manager.Id;
            }

            emp.UpdatedBy = userId;
            emp.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new UpdateEmployeeResponse(
                emp.Id,
                emp.EmployeeNumber,
                emp.JobTitle ?? "N/A",
                emp.HireDate,
                emp.DepartmentId,
                emp.IsDeleted,
                emp.ManagerId
            );

            return ResultT<UpdateEmployeeResponse>.Success(response);
        }
    }
}
