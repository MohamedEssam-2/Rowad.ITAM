using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAllDeletedAssets
{
    public class GetAllDeletedAssetsHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<GetAllDeletedAssetsQuery, ResultT<PaginatedList<AssetResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetResponse>>> Handle(GetAllDeletedAssetsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<PaginatedList<AssetResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var query = _context.Assets
               .IgnoreQueryFilters()
               .AsNoTracking()
               .Where(a => a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(a =>
                    a.Name.Contains(search) ||
                    a.AssetTag.Contains(search) ||
                    (a.SerialNumber != null &&
                     a.SerialNumber.Contains(search)));
            }

            if (request.CategoryId.HasValue)
            {
                query = query.Where(a =>
                    a.CategoryId == request.CategoryId.Value);
            }

            if (request.AssetStatus.HasValue)
            {
                query = query.Where(a =>
                    a.Status == request.AssetStatus.Value);
            }

            if (request.AssetCondition.HasValue)
            {
                query = query.Where(a =>
                    a.Condition == request.AssetCondition.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var assets = await query
                .OrderBy(a => a.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => new AssetResponse(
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
                ))
                .ToListAsync(cancellationToken);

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
