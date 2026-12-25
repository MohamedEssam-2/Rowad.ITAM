using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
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
    public class GetAllReturnedAssetAssignmentsHandler(IApplicationDbContext _context) : IRequestHandler<GetAllReturnedAssetAssignmentsQuery,ResultT<PaginatedList<AssetAssignmentResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetAssignmentResponse>>> Handle(GetAllReturnedAssetAssignmentsQuery request,CancellationToken cancellationToken)
        {
            var query = _context.AssetAssignments
                .AsNoTracking()
                .Where(x => x.ReturnedAt != null);

            if (request.EmployeeId.HasValue)
                query = query.Where(x =>x.EmployeeId == request.EmployeeId);

            if (request.DepartmentId.HasValue)
                query = query.Where(x =>x.DepartmentId == request.DepartmentId);

            if (request.AssetId.HasValue)
                query = query.Where(x =>x.AssetId == request.AssetId);

            var totalCount = await query.CountAsync(cancellationToken);

            var result = await query
                .OrderByDescending(x => x.ReturnedAt)
                .ThenByDescending(x => x.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new AssetAssignmentResponse(
                    x.Id,

                    new AssignmentAssetResponse(
                        x.Asset.Id,
                        x.Asset.Name,
                        x.Asset.AssetTag
                    ),

                    x.Employee != null
                        ? new AssignmentEmployeeResponse(
                            x.Employee.Id,
                            x.Employee.User.FullName
                        )
                        : null,

                    x.Department != null
                        ? new AssignmentDepartmentResponse(
                            x.Department.Id,
                            x.Department.Name
                        )
                        : null,

                    x.Request != null
                        ? new AssignmentRequestResponse(
                            x.Request.Id,
                            x.Request.Status
                        )
                        : null,

                    x.AssignedById,
                    x.AssignedAt,
                    x.ReturnedAt,
                    x.ConditionAtAssignment,
                    x.ConditionAtReturn,
                    x.AssignmentNotes,
                    x.ReturnNotes

                )).ToListAsync(cancellationToken);

            var response = new PaginatedList<AssetAssignmentResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = result
            };

            return ResultT<PaginatedList<AssetAssignmentResponse>>
                .Success(response);
        }
    }
}
