using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;

public class OffboardEmployeeHandler(IApplicationDbContext _context,UserManager<ApplicationUser> _userManager,ICurrentUserService _currentUser): IRequestHandler<OffboardEmployeeCommand, ResultT<OffboardEmployeeResponse>>
{
    public async Task<ResultT<OffboardEmployeeResponse>> Handle(OffboardEmployeeCommand request,CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return ResultT<OffboardEmployeeResponse>.Failure("User Is Not Authorized", ErrorType.Unauthorized);
        }

        var emp = await _context.EmployeeProfile.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (emp == null)
        {
            return ResultT<OffboardEmployeeResponse>.Failure("Employee Is Not Found", ErrorType.NotFound);
        }

        if (emp.IsDeleted)
        {
            return ResultT<OffboardEmployeeResponse>.Failure("Employee Is Already Deleted", ErrorType.Conflict);
        }

        var user = await _userManager.FindByIdAsync(emp.UserId);

        if (user == null)
        {
            return ResultT<OffboardEmployeeResponse>.Failure("User Is Not Found", ErrorType.NotFound);
        }

        if (!user.IsActive)
        {
            return ResultT<OffboardEmployeeResponse>.Failure("User Is Not Active Already .", ErrorType.Conflict);
        }

        var activeRequests = await _context.AssetRequests
                            .Where(r => r.EmployeeId == emp.Id &&
                            (r.Status == AssetRequestStatus.Pending ||
                             r.Status == AssetRequestStatus.Approved))
                            .ToListAsync(cancellationToken);

        foreach (var assetRequest in activeRequests)
        {
            assetRequest.Status = AssetRequestStatus.Cancelled;
            assetRequest.UpdatedAt = DateTime.UtcNow;
            assetRequest.UpdatedBy = userId;
        }

        var hasActiveAssignments = await _context.AssetAssignments
            .AnyAsync(a => a.EmployeeId == emp.Id&& a.ReturnedAt == null, cancellationToken);

        if (hasActiveAssignments)
        {
            return ResultT<OffboardEmployeeResponse>.Failure(
                "Employee must return all assigned assets before offboarding.",
                ErrorType.Conflict);
        }

        emp.IsDeleted = true;
        emp.DeletedAt = DateTime.UtcNow;
        emp.DeletedBy = userId;


        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));

            return ResultT<OffboardEmployeeResponse>.Failure(errors, ErrorType.Failure);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var response = new OffboardEmployeeResponse
            (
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