using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Commands.RestoreAsset
{
    public class RestoreAssetHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<RestoreAssetCommand, ResultT<AssetResponse>>
    {
        public async Task<ResultT<AssetResponse>> Handle(RestoreAssetCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssetResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var asset = await _context.Assets.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
            if (asset == null)
            {
                return ResultT<AssetResponse>.Failure("Asset Is Not Found .", ErrorType.NotFound); 
            }

            if (!asset.IsDeleted)
            {
                return ResultT<AssetResponse>.Failure("Asset Is Not Deleted  .", ErrorType.Conflict);
            }

            var category = await _context.AssetCategories.FirstOrDefaultAsync(c => c.Id == asset.CategoryId, cancellationToken);

            if (category == null)
            {
                return ResultT<AssetResponse>.Failure("Asset Category is deleted or not found. Restore the category first.",ErrorType.Conflict);
            }

            if (!category.IsActive)
            {
                return ResultT<AssetResponse>.Failure("Cannot restore Asset because its Category is inactive.",ErrorType.Conflict);
            }

            var assetTagExists = await _context.Assets.AnyAsync(a => a.AssetTag == asset.AssetTag,cancellationToken);

            if (assetTagExists)
            {
                return ResultT<AssetResponse>.Failure("Another active Asset already has this AssetTag.",ErrorType.Conflict);
            }


            if (!string.IsNullOrWhiteSpace(asset.SerialNumber))
            {
                var serialNumberExists = await _context.Assets.AnyAsync(a => a.SerialNumber == asset.SerialNumber,cancellationToken);

                if (serialNumberExists)
                {
                    return ResultT<AssetResponse>.Failure("Another active Asset already has this SerialNumber.",ErrorType.Conflict);
                }
            }

            asset.IsDeleted = false;
            asset.DeletedAt = null;
            asset.DeletedBy = null;
            
            asset.UpdatedAt = DateTime.UtcNow;
            asset.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetResponse(
                asset.Id,
                asset.AssetTag,
                asset.Name,
                asset.SerialNumber,
                asset.Model,
                asset.Brand,
                asset.CategoryId,
                asset.PurchaseDate,
                asset.PurchasePrice,
                asset.WarrantyExpiryDate,
                asset.Condition,
                asset.Status,
                asset.Description,
                asset.IsDeleted
            );

            return ResultT<AssetResponse>.Success(response);

        }
    }
}
