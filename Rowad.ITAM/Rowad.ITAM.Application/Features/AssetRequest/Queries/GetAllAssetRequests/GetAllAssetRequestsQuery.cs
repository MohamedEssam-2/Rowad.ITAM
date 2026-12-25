using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.Shared;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAllAssetRequests
{
    public record GetAllAssetRequestsQuery (int PageSize = 5, int PageIndex = 1, AssetRequestStatus? Status = AssetRequestStatus.Pending)
    :IRequest<ResultT<PaginatedList<AssetRequestsResponse>>>;
    
}
