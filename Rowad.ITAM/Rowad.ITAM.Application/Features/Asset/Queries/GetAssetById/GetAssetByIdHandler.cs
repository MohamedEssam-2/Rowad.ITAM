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

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAssetById
{
    public class GetAssetByIdHandler (IApplicationDbContext _context ): IRequestHandler<GetAssetByIdQuery, ResultT<AssetResponse>>
    {
        public async Task<ResultT<AssetResponse>> Handle(GetAssetByIdQuery request, CancellationToken cancellationToken)
        {
            var Asset = await _context.Assets.AsNoTracking()
                        .Where(a => a.Id == request.Id)
                        .Select(a => new AssetResponse
                        (
                            a.Id,
                            a.AssetTag,
                            a.Name,
                            a.SerialNumber,
                            a.Model,
                            a.Brand,
                            a.CategoryId,
                            a.PurchaseDate,
                            a.PurchasePrice,
                            a.WarrantyExpiryDate,
                            a.Condition,
                            a.Status,
                            a.Description,
                            a.IsDeleted
                        )).FirstOrDefaultAsync(cancellationToken);

            if (Asset == null)
            {
                return ResultT<AssetResponse>.Failure("Asset not found",ErrorType.NotFound);
            }

            return ResultT<AssetResponse>.Success(Asset);
        }
    }
}
