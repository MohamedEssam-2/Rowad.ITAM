using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.ReturnAssetByEmployee
{
    public class ReturnAssetHandler(IApplicationDbContext _context , ICurrentUserService _currentUser , UserManager<ApplicationUser> _userManager) : IRequestHandler<ReturnAssetCommand, ResultT<ReturnAssetResponse>>
    {
        public async Task<ResultT<ReturnAssetResponse>> Handle(ReturnAssetCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<ReturnAssetResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<ReturnAssetResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<ReturnAssetResponse>.Failure("User account is inactive", ErrorType.Conflict);
            }


            var assignment = await _context.AssetAssignments
                .Include(a => a.Asset)
                .Include(a => a.Employee)
                .ThenInclude(e => e.User)
                .Include(a => a.Department)
                .FirstOrDefaultAsync(a => a.Id == request.AssignmentId , cancellationToken);

            if (assignment == null)
            {
                return ResultT<ReturnAssetResponse>.Failure("Asset assignment was not found for the specified employee.", ErrorType.NotFound);
            }

            if (assignment.ReturnedAt != null)
            {
                return ResultT<ReturnAssetResponse>.Failure("Asset has already been returned.", ErrorType.Conflict);
            }
            if (assignment.EmployeeId == null && assignment.DepartmentId == null)
            {
                return ResultT<ReturnAssetResponse>.Failure("Assignment must belong to an employee or department.",
                    ErrorType.Conflict);
            }

            if (assignment.EmployeeId != null && assignment.DepartmentId != null)
            {
                return ResultT<ReturnAssetResponse>.Failure("Assignment cannot belong to both employee and department.",
                    ErrorType.Conflict);
            }



            var now = DateTime.UtcNow;

            // Update Assignment
            assignment.ReturnedAt = now;
            assignment.ConditionAtReturn = request.ConditionAtReturn;
            assignment.ReturnNotes = request.ReturnNotes;
            assignment.UpdatedBy = userId;
            assignment.UpdatedAt = now;

            // Update Asset
            var asset = assignment.Asset;

            asset.Condition = request.ConditionAtReturn;

            asset.Status = request.ConditionAtReturn == AssetCondition.Damaged
                ? AssetStatus.UnderMaintenance
                : AssetStatus.Available;

            asset.UpdatedBy = userId;
            asset.UpdatedAt = now;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new ReturnAssetResponse
                (
                           assignment.Id,
                          
                           new AssignmentAssetResponse(
                               assignment.Asset.Id,
                               assignment.Asset.Name,
                               assignment.Asset.AssetTag
                           ),
                          
                           assignment.Employee != null
                               ? new AssignmentEmployeeResponse(
                                   assignment.Employee.Id,
                                   assignment.Employee.User.FullName
                               )
                               : null,
                          
                           assignment.Department != null
                               ? new AssignmentDepartmentResponse(
                                   assignment.Department.Id,
                                   assignment.Department.Name
                               )
                               : null,
                          
                           now,
                           request.ConditionAtReturn,
                           request.ReturnNotes  
                );

            return ResultT<ReturnAssetResponse>.Success(response);

        }
    }
}
