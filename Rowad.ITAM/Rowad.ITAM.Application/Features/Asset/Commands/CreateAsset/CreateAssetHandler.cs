using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Commands.CreateAsset
{
    public class CreateAssetHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<CreateAssetCommand, ResultT<AssetResponse>>
    {
        public async Task<ResultT<AssetResponse>> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssetResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var assetTag = await _context.Assets.AnyAsync(a => a.AssetTag == request.AssetTag, cancellationToken);  
            if (assetTag)
            {
                return ResultT<AssetResponse>.Failure("Asset with the same AssetTag already exists.", ErrorType.Conflict);
            }

            if (!string.IsNullOrWhiteSpace(request.SerialNumber))
            {
                var serialNumberExists = await _context.Assets
                    .AnyAsync(a => a.SerialNumber == request.SerialNumber,cancellationToken);

                if (serialNumberExists)
                {
                    return ResultT<AssetResponse>.Failure(
                        "Asset with the same SerialNumber already exists.",ErrorType.Conflict);
                }
            }

            var category = await _context.AssetCategories.FirstOrDefaultAsync(a => a.Id == request.CategoryId, cancellationToken);
            if (category == null)
            {
                return ResultT<AssetResponse>.Failure("Category not found.", ErrorType.NotFound);
            }

            if (!category.IsActive)
            {
                return ResultT<AssetResponse>.Failure("Cannot create an asset under an inactive category.",ErrorType.Validation);
            }


            var asset = new Rowad.ITAM.Domain.Entities.Asset
            {
                AssetTag = request.AssetTag,
                Name = request.Name,
                CategoryId = request.CategoryId,
                SerialNumber = request.SerialNumber,
                Description = request.Description,
                WarrantyExpiryDate = request.WarrantyExpiryDate,
                Model = request.Model,
                Brand = request.Brand,
                PurchasePrice = request.PurchasePrice,
                PurchaseDate = request.PurchaseDate,
                Condition = request.Condition,
                Status = request.Status,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Assets.Add(asset);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetResponse
                (
                    asset.Id,
                    asset.AssetTag ,
                    asset.Name,
                    asset.SerialNumber ?? "N/A",
                    asset.Model ?? "N/A",
                    asset.Brand ?? "N/A",
                    asset.CategoryId,
                    asset.PurchaseDate ,
                    asset.PurchasePrice,
                    asset.WarrantyExpiryDate,
                    asset.Condition ,
                    asset.Status,
                    asset.Description ?? "N/A",
                    asset.IsDeleted
                );

            return ResultT<AssetResponse>.Success(response);


        }
    }
}
