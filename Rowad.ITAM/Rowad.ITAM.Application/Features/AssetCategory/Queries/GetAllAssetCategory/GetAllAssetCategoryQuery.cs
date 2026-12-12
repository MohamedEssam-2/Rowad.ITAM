using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAllAssetCategory
{
    public record GetAllAssetCategoryQuery (int PageSize = 5, int PageIndex = 1, string? Search = null , bool? IsActive = true ) : IRequest<ResultT<PaginatedList<AssetCategoryResponse>>>
    {
    }
}
