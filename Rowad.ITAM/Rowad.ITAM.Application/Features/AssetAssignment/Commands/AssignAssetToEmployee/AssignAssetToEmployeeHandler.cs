using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee
{
    public class AssignAssetToEmployeeHandler (IApplicationDbContext _context , ICurrentUserService _currentUser , UserManager<ApplicationUser> _userManager) : IRequestHandler<AssignAssetToEmployeeCommand, ResultT<AssignAssetToEmployeeResponse>>
    {
        public async Task<ResultT<AssignAssetToEmployeeResponse>> Handle(AssignAssetToEmployeeCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("User account is inactive", ErrorType.Conflict);
            }

            var employee = await _context.EmployeeProfile
                          .Include(e => e.User)
                          .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

            if (employee == null)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Employee was not Found.", ErrorType.NotFound);
            }

            if (!employee.User.IsActive)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Employee account is inactive.", ErrorType.Conflict);
            }

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.AssetId, cancellationToken);
            if (asset == null)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset was not Found.", ErrorType.NotFound);
            }

            if (asset.Status != AssetStatus.Available)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset is not available for assignment.", ErrorType.Conflict);
            }

            if (asset.Condition == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Damaged assets cannot be assigned.", ErrorType.Conflict);
            }

            if (request.ConditionAtAssignment == AssetCondition.Damaged)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset cannot be assigned in a damaged condition.", ErrorType.Validation);
            }

            var assetRequest = await _context.AssetRequests.FirstOrDefaultAsync(r => r.Id == request.RequestId, cancellationToken);
            if(assetRequest == null)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset Request was not Found.", ErrorType.NotFound);
            }

            if (assetRequest.Status != AssetRequestStatus.Approved) 
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset Request must be approved before assignment.", ErrorType.Conflict);
            }

            if (assetRequest.EmployeeId != employee.Id)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset Request does not belong to this employee.", ErrorType.Conflict);
            }

            if (assetRequest.CategoryId != asset.CategoryId)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset category does not match the requested category.",ErrorType.Conflict);
            }

            var requestAlreadyAssigned = await _context.AssetAssignments
                   .AnyAsync(a =>a.RequestId == assetRequest.Id,cancellationToken);

            if (requestAlreadyAssigned)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure("Asset Request has already been fulfilled.",ErrorType.Conflict);
            }

            var hasActiveAssignment = await _context.AssetAssignments
              .AnyAsync(a => a.AssetId == asset.Id &&a.ReturnedAt == null,cancellationToken);

            if (hasActiveAssignment)
            {
                return ResultT<AssignAssetToEmployeeResponse>.Failure(
                    "Asset already has an active assignment.",
                    ErrorType.Conflict);
            }

            var assetAssignment = new Rowad.ITAM.Domain.Entities.AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = employee.Id,
                DepartmentId = null,
                AssignedById = userId,
                RequestId = assetRequest?.Id,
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

            assetRequest.Status = AssetRequestStatus.Fulfilled;
            assetRequest.UpdatedAt = DateTime.UtcNow;
            assetRequest.UpdatedBy = userId;

            _context.AssetAssignments.Add(assetAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssignAssetToEmployeeResponse(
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
                 asset.WarrantyExpiryDate,

                 assetRequest?.Id,
                 assetRequest?.RequestDate,
                 assetRequest?.Status
             );

            return ResultT<AssignAssetToEmployeeResponse>.Success(response);

        }
    }
}
