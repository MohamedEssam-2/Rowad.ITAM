
using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetDeletedAssetCategory
{
    public class GetDeletedAssetCategoryHandler(IApplicationDbContext _context,ICurrentUserService _currentUser) : IRequestHandler<GetDeletedAssetCategoryQuery, ResultT<PaginatedList<AssetCategoryResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetCategoryResponse>>> Handle(GetDeletedAssetCategoryQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<PaginatedList<AssetCategoryResponse>>.Failure("User is not authorized.",ErrorType.Unauthorized);
            }

            var query = _context.AssetCategories
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(x => x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Name.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var assetCategories = await query
                .OrderBy(x => x.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new AssetCategoryResponse(
                    x.Id,
                    x.Name,
                    x.Description ?? "No Description",
                    x.IsActive,
                    x.IsDeleted
                ))
                .ToListAsync(cancellationToken);

            var response = new PaginatedList<AssetCategoryResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = assetCategories
            };

            return ResultT<PaginatedList<AssetCategoryResponse>>.Success(response);
        }
    }
}
