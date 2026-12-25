using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment
{
    public class AssignAssetToDepartmentHandler(IApplicationDbContext _context , ICurrentUserService _currentUser , UserManager<ApplicationUser> _userManager) : IRequestHandler<AssignAssetToDepartmentCommand, ResultT<AssignAssetToDepartmentResponse>>
    {
        public async Task<ResultT<AssignAssetToDepartmentResponse>> Handle(AssignAssetToDepartmentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("User account is inactive", ErrorType.NotFound);
            }

            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.DepartmentId, cancellationToken);
           
            if (department == null)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Department was not Found.", ErrorType.NotFound);
            }

            if (!department.IsActive)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Department  is inactive.", ErrorType.NotFound);
            }

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.AssetId, cancellationToken);
            if (asset == null)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Asset was not Found.", ErrorType.NotFound);
            }

            if (asset.Status != AssetStatus.Available)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Asset is not available for assignment.", ErrorType.Conflict);
            }

            if (asset.Condition == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Damaged assets cannot be assigned.", ErrorType.Conflict);
            }

            if (request.ConditionAtAssignment == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Asset cannot be assigned in a damaged condition.", ErrorType.Validation);
            }
        
            var hasActiveAssignment = await _context.AssetAssignments
              .AnyAsync(a => a.AssetId == asset.Id && a.ReturnedAt == null, cancellationToken);

            if (hasActiveAssignment)
            {
                return ResultT<AssignAssetToDepartmentResponse>.Failure("Asset already has an active assignment.",ErrorType.Conflict);
            }

            var assetAssignment = new Rowad.ITAM.Domain.Entities.AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = null,
                DepartmentId = request.DepartmentId,
                AssignedById = userId,
                RequestId = null,
                AssignedAt = DateTime.UtcNow,
                ConditionAtAssignment = request.ConditionAtAssignment,
                AssignmentNotes = request.AssignmentNotes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
            };

            asset.Status = AssetStatus.Assigned;
            asset.Condition = request.ConditionAtAssignment;
            asset.UpdatedAt = DateTime.UtcNow;
            asset.UpdatedBy = userId;


            _context.AssetAssignments.Add(assetAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssignAssetToDepartmentResponse(
                assetAssignment.Id,
                assetAssignment.AssignedAt,
                assetAssignment.AssignedById,
                assetAssignment.AssignmentNotes,

               department.Id,
               department.Name,
               department.Code,
               department.Description??"N/A",
               department.IsActive,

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

            return ResultT<AssignAssetToDepartmentResponse>.Success(response);






        }
    }
}
