using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToNewEmployee
{
    public class AssignAssetToNewEmployeeHandler(IApplicationDbContext _context,ICurrentUserService _currentUser,UserManager<ApplicationUser> _userManager) : IRequestHandler<AssignAssetToNewEmployeeCommand,ResultT<AssignAssetToNewEmployeeResponse>>
    {
        public async Task<ResultT<AssignAssetToNewEmployeeResponse>> Handle(AssignAssetToNewEmployeeCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "User was not found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "User account is inactive.", ErrorType.Conflict);
            }

            var employee = await _context.EmployeeProfile
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId,cancellationToken);

            if (employee == null)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Employee was not found.", ErrorType.NotFound);
            }

            if (!employee.User.IsActive)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Employee account is inactive.", ErrorType.Conflict);
            }

       
            var today = DateTime.UtcNow.Date;

            if (!employee.HireDate.HasValue ||
                employee.HireDate.Value.Date < today.AddDays(-30) ||
                employee.HireDate.Value.Date > today)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Employee is not eligible for new employee assignment.",ErrorType.Conflict);
            }

            var asset = await _context.Assets
                       .FirstOrDefaultAsync(a => a.Id == request.AssetId, cancellationToken);

            if (asset == null)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Asset was not found.", ErrorType.NotFound);
            }

            if (asset.Status != AssetStatus.Available)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Asset is not available for assignment.",ErrorType.Conflict);
            }
            if (asset.Condition == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure("Damaged assets cannot be assigned.", ErrorType.Conflict);
            }

            if (request.ConditionAtAssignment == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure("Asset cannot be assigned in a damaged condition.", ErrorType.Validation);
            }
            var hasActiveAssignment = await _context.AssetAssignments
                .AnyAsync(a => a.AssetId == asset.Id &&
                               a.ReturnedAt == null,
                                cancellationToken  );

            if (hasActiveAssignment)
            {
                return ResultT<AssignAssetToNewEmployeeResponse>.Failure(
                    "Asset already has an active assignment.",ErrorType.Conflict);
            }

            var assetAssignment = new Rowad.ITAM.Domain.Entities.AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = employee.Id,
                DepartmentId = null,
                RequestId = null,

                AssignedById = userId,
                AssignedAt = DateTime.UtcNow,

                ConditionAtAssignment = request.ConditionAtAssignment,
                AssignmentNotes = request.AssignmentNotes,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            asset.Status = AssetStatus.Assigned;
            asset.Condition = request.ConditionAtAssignment;
            asset.UpdatedAt = DateTime.UtcNow;
            asset.UpdatedBy = userId;

            _context.AssetAssignments.Add(assetAssignment);

            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssignAssetToNewEmployeeResponse(
                assetAssignment.Id,
                assetAssignment.AssignedAt,
                assetAssignment.AssignedById,
                assetAssignment.AssignmentNotes,

                employee.Id,
                employee.User.FullName,
                employee.EmployeeNumber,
                employee.JobTitle,
                employee.HireDate,

                asset.Id,
                asset.Name,
                asset.AssetTag,
                asset.SerialNumber,
                asset.CategoryId,
                asset.Model,
                asset.Brand,
                assetAssignment.ConditionAtAssignment,
                asset.PurchaseDate,
                asset.PurchasePrice,
                asset.WarrantyExpiryDate
            );

            return ResultT<AssignAssetToNewEmployeeResponse>.Success(response);
        }
    }
}
