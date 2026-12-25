using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.MyAssignments
{
    public record GetMyAssignmentsQuery(
         int PageIndex = 1,
         int PageSize = 10,
         bool? IsReturned = null
     ) : IRequest<ResultT<PaginatedList<AssetAssignmentResponse>>>;

}
