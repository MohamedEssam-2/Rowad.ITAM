using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAllDeletedAssets
{
    public record GetAllDeletedAssetsQuery(
        int PageSize = 5,
        int PageIndex = 1,
        string? Search = null,
        int? CategoryId = null,
        AssetStatus? AssetStatus = null,
        AssetCondition? AssetCondition = null) :IRequest<ResultT<PaginatedList<AssetResponse>>>;
    
}
