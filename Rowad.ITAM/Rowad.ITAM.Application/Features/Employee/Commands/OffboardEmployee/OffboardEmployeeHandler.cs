using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee
{
    public class OffboardEmployeeHandler(IApplicationDbContext _context,UserManager<ApplicationUser> _userManager, ICurrentUserService _currentUser)
        : IRequestHandler<OffboardEmployeeCommand,ResultT<OffboardEmployeeResponse>>
    {
        public async Task<ResultT<OffboardEmployeeResponse>> Handle(OffboardEmployeeCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<OffboardEmployeeResponse>.Failure("User is not authorized.",ErrorType.Unauthorized);
            }

            var emp = await _context.EmployeeProfile
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == request.Id,cancellationToken);

            if (emp is null)
            {
                return ResultT<OffboardEmployeeResponse>.Failure("Employee not found.",ErrorType.NotFound);
            }

            if (emp.IsDeleted)
            {
                return ResultT<OffboardEmployeeResponse>.Failure("Employee is already offboarded.",ErrorType.Conflict);
            }

            if (emp.UserId == userId)
            {
                return ResultT<OffboardEmployeeResponse>.Failure("You cannot offboard your own account.",ErrorType.Validation);
            }

            var user = await _userManager.FindByIdAsync(emp.UserId);

            if (user is null)
            {
                return ResultT<OffboardEmployeeResponse>.Failure( "User not found.",ErrorType.NotFound);
            }

            // Protect the last active admin
            if (user.IsActive &&await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");

                var hasAnotherActiveAdmin = admins.Any(a => a.IsActive && a.Id != user.Id);

                if (!hasAnotherActiveAdmin)
                {
                    return ResultT<OffboardEmployeeResponse>.Failure( "Cannot offboard the last active admin.", ErrorType.Conflict);
                }
            }

            // Check active assignments
            var hasActiveAssignments = await _context.AssetAssignments
                                      .AnyAsync(a => a.EmployeeId == emp.Id &&a.ReturnedAt == null,cancellationToken);

            if (hasActiveAssignments)
            {
                return ResultT<OffboardEmployeeResponse>.Failure("Employee must return all assigned assets before offboarding.",ErrorType.Conflict);
            }

            // Check subordinates
            var hasSubordinates = await _context.EmployeeProfile
                                 .AnyAsync(e => e.ManagerId == emp.Id,cancellationToken);

            if (hasSubordinates)
            {
                return ResultT<OffboardEmployeeResponse>.Failure("Reassign all subordinates before offboarding this employee.",ErrorType.Conflict);
            }

            await using var transaction = await _context.BeginTransactionAsync(cancellationToken);

            try
            {
                var now = DateTime.UtcNow;

                // Cancel active requests
                var activeRequests = await _context.AssetRequests
                    .Where(r => r.EmployeeId == emp.Id &&
                        (r.Status == AssetRequestStatus.Pending || r.Status == AssetRequestStatus.Approved))
                    .ToListAsync(cancellationToken);

                foreach (var assetRequest in activeRequests)
                {
                    assetRequest.Status = AssetRequestStatus.Cancelled;
                    assetRequest.UpdatedAt = now;
                    assetRequest.UpdatedBy = userId;
                }

                // Soft delete employee
                emp.IsDeleted = true;
                emp.DeletedAt = now;
                emp.DeletedBy = userId;

                // Deactivate account
                if (user.IsActive)
                {
                    user.IsActive = false;

                    var result = await _userManager.UpdateAsync(user);

                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync(cancellationToken);

                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                        return ResultT<OffboardEmployeeResponse>.Failure( errors, ErrorType.Failure);
                    }
                }

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);

                throw;
            }

            var response = new OffboardEmployeeResponse(
                emp.Id,
                emp.EmployeeNumber,
                emp.JobTitle ?? "N/A",
                emp.HireDate,
                emp.DepartmentId,
                emp.IsDeleted,
                emp.ManagerId
            );

            return ResultT<OffboardEmployeeResponse>.Success(response);
        }
    }
}