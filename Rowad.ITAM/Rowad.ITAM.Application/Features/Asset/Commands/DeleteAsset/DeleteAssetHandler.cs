using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Commands.DeleteAsset
{
    public class DeleteAssetHandler (IApplicationDbContext _context , ICurrentUserService _currentUser): IRequestHandler<DeleteAssetCommand, ResultT<AssetResponse>>
    {
        public async Task<ResultT<AssetResponse>> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssetResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id , cancellationToken);
            if (asset == null)
            {
                return ResultT<AssetResponse>.Failure("Asset Is not Found.", ErrorType.NotFound);
            }

            var hasActiveAssignment = await _context.AssetAssignments
                            .AnyAsync(a => a.AssetId == request.Id && a.ReturnedAt == null, cancellationToken);
           
            if (hasActiveAssignment)
            {
                return ResultT<AssetResponse>.Failure("Cant Delete an Asset with an Active Assignment ", ErrorType.Conflict);
            }

            var hasPendingRequest = await _context.AssetAssignments
                            .AnyAsync(a => a.AssetId == request.Id
                                      && a.RequestId.HasValue
                                      && a.Request != null
                                      && a.Request.Status == Domain.Enum.AssetRequestStatus.Pending,
                                      cancellationToken);

            if (hasPendingRequest)
            {
                return ResultT<AssetResponse>.Failure("Cant Delete an Asset Linked to a Pending Request .", ErrorType.Conflict);
            }

            if (asset.Status == AssetStatus.Assigned)
            {
                return ResultT<AssetResponse>.Failure("Cannot delete an assigned asset.",ErrorType.Conflict);
            }

            var hasOngoingMaintenace = await _context.MaintenanceRecords
                            .AnyAsync(m => m.AssetId == request.Id
                                      &&( m.Status == Domain.Enum.MaintenanceStatus.Pending || m.Status == Domain.Enum.MaintenanceStatus.InProgress),
                                      cancellationToken);

            if (hasOngoingMaintenace)
            {
                return ResultT<AssetResponse>.Failure("Cant Delete an Asset With Ongoing Maintenace.", ErrorType.Conflict);   
            }
            asset.IsDeleted = true;
            asset.DeletedAt = DateTime.UtcNow;
            asset.DeletedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);


            var response = new AssetResponse
               (
                   asset.Id,
                   asset.AssetTag,
                   asset.Name,
                   asset.SerialNumber ?? "N/A",
                   asset.Model ?? "N/A",
                   asset.Brand ?? "N/A",
                   asset.CategoryId,
                   asset.PurchaseDate,
                   asset.PurchasePrice,
                   asset.WarrantyExpiryDate,
                   asset.Condition,
                   asset.Status,
                   asset.Description ?? "N/A",
                   asset.IsDeleted
               );

            return ResultT<AssetResponse>.Success(response);

        }
    }
}
