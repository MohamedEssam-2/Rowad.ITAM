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

namespace Rowad.ITAM.Application.Features.Asset.Commands.UpdateAsset
{
    public class UpdateAssetHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<UpdateAssetCommand, ResultT<AssetResponse>>
    {
        public async Task<ResultT<AssetResponse>> Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssetResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
            if (asset == null)
            {
                return ResultT<AssetResponse>.Failure("Asset Is not Found.", ErrorType.NotFound);
            }

            if (request.CategoryId.HasValue)
            {
                var category = await _context.AssetCategories
                    .FirstOrDefaultAsync(c => c.Id == request.CategoryId.Value, cancellationToken);

                if (category == null)
                {
                    return ResultT<AssetResponse>.Failure(
                        "Asset Category Is not Found.", ErrorType.NotFound);
                }

                if (!category.IsActive)
                {
                    return ResultT<AssetResponse>.Failure(
                        "Cannot assign an asset to an inactive category.",
                        ErrorType.Validation);
                }

                asset.CategoryId = category.Id;
            }

            if (!string.IsNullOrWhiteSpace(request.AssetTag))
            {
                var assetTag = request.AssetTag.Trim();
                var AssetTagExists = await _context.Assets.AnyAsync(a => a.Id != request.Id && a.AssetTag == assetTag , cancellationToken);
                if (AssetTagExists)
                {
                    return ResultT<AssetResponse>.Failure("Asset Tag is Already Exists .", ErrorType.Conflict);
                }
                asset.AssetTag = assetTag;
            }

            if (!string.IsNullOrWhiteSpace(request.SerialNumber))
            {
                var serialNumberExist = await _context.Assets.AnyAsync(a => a.Id != request.Id && a.SerialNumber == request.SerialNumber, cancellationToken);
                if (serialNumberExist)
                {
                    return ResultT<AssetResponse>.Failure("Serial Number is Already Exists .", ErrorType.Conflict);
                }

                asset.SerialNumber = request.SerialNumber;
            }

            if (request.Name != null)
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                {
                    return ResultT<AssetResponse>.Failure("Asset Name cannot be empty.",ErrorType.Failure);
                }

                asset.Name = request.Name.Trim();
            }


            if (request.Model != null)
                asset.Model = string.IsNullOrWhiteSpace(request.Model)
                    ? null
                    : request.Model.Trim();


            if (request.Brand != null)
                asset.Brand = string.IsNullOrWhiteSpace(request.Brand)
                    ? null
                    : request.Brand.Trim();


            if (request.PurchaseDate.HasValue)
            {
                asset.PurchaseDate = request.PurchaseDate.Value;
            }


            if (request.PurchasePrice.HasValue)
            {
                asset.PurchasePrice = request.PurchasePrice.Value;
            }


            if (request.WarrantyExpiryDate.HasValue)
            {
                asset.WarrantyExpiryDate = request.WarrantyExpiryDate.Value;
            }

            if (request.Condition.HasValue)
            {
                asset.Condition = request.Condition.Value;
            }

            if (request.Status.HasValue)
            {
                var hasActiveAssignment = await _context.AssetAssignments
                    .AnyAsync(a => a.AssetId == asset.Id &&a.ReturnedAt == null,cancellationToken);

                if ( hasActiveAssignment && request.Status.Value != asset.Status)
                {
                    return ResultT<AssetResponse>.Failure( "Cannot change asset status while it has an active assignment.", ErrorType.Conflict);
                }

                if (!hasActiveAssignment && request.Status.Value == AssetStatus.Assigned)
                {
                    return ResultT<AssetResponse>.Failure("Cannot manually assign an asset. Use the Asset Assignment workflow.", ErrorType.Validation);
                }

                asset.Status = request.Status.Value;
            }

            if (request.Description != null)
                asset.Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim();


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
