using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetCategory.Shared;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAllAssetCategory
{
    public class GetAllAssetCategoryHandler(IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<GetAllAssetCategoryQuery, ResultT<PaginatedList<AssetCategoryResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetCategoryResponse>>> Handle(GetAllAssetCategoryQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<PaginatedList<AssetCategoryResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var query = _context.AssetCategories.AsNoTracking();

            if (_currentUser.Role == "Employee")
            {
                query = query.Where(c => c.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(d => d.Name.Contains(search));
            }
            if (request.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.IsActive.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var assetCategory = await query
                .OrderBy(d => d.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new AssetCategoryResponse(
                    x.Id,
                    x.Name,
                    x.Description ?? "No Description",
                    x.IsActive,
                    x.IsDeleted
                )).ToListAsync(cancellationToken);



            var response = new PaginatedList<AssetCategoryResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = assetCategory
            };

            return ResultT<PaginatedList<AssetCategoryResponse>>.Success(response);
        }
    }
}
