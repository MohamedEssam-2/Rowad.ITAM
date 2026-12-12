
using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetDeletedAssetCategory
{
    public record GetDeletedAssetCategoryQuery(
        int PageSize = 5,
        int PageIndex = 1,
        string? Search = null
    ) : IRequest<ResultT<PaginatedList<AssetCategoryResponse>>>;
}
