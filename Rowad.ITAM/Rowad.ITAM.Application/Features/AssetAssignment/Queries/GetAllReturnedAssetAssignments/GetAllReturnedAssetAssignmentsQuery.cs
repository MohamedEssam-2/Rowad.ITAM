using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllReturnedAssetAssignments
{
    public record GetAllReturnedAssetAssignmentsQuery(
    int PageIndex = 1,
    int PageSize = 10,
    int? EmployeeId = null,
    int? DepartmentId = null,
    int? AssetId = null
) : IRequest<ResultT<PaginatedList<AssetAssignmentResponse>>>;
}
