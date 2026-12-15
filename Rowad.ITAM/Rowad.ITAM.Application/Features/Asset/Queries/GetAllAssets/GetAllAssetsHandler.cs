using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAllAssets
{
    public class GetAllAssetsHandler(IApplicationDbContext _context) : IRequestHandler<GetAllAssetsQuery, ResultT<PaginatedList<AssetResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetResponse>>> Handle(GetAllAssetsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Assets.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(d => d.Name.Contains(search) || d.AssetTag.Contains(search) || d.SerialNumber!=null && d.SerialNumber.Contains(search));
            }

            if (request.CategoryId.HasValue)
            {
                query = query.Where(a=> a.CategoryId == request.CategoryId.Value);  
            }

            if (request.AssetStatus.HasValue)
            {
                query = query.Where(a => a.Status == request.AssetStatus.Value);
            }

            if (request.AssetCondition.HasValue)
            {
                query = query.Where(a => a.Condition == request.AssetCondition.Value);  
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var assets = await query
                         .OrderBy(a => a.Id)
                         .Skip((request.PageIndex - 1) * request.PageSize)
                         .Take(request.PageSize)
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
                        )).ToListAsync(cancellationToken);

            var response = new PaginatedList<AssetResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = assets
            };
            
            return ResultT<PaginatedList<AssetResponse>>.Success(response);



        }
    }
}
