using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Asset.Shared;

using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments
{
    public class GetAllAssetAssignmentsQueryHandler(
      IApplicationDbContext _context
  ) : IRequestHandler<GetAllAssetAssignmentsQuery,
      ResultT<PaginatedList<AssetAssignmentResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetAssignmentResponse>>> Handle(
            GetAllAssetAssignmentsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.AssetAssignments
                .AsNoTracking()
                .AsQueryable();

            if (request.EmployeeId.HasValue)
                query = query.Where(x =>
                    x.EmployeeId == request.EmployeeId);

            if (request.DepartmentId.HasValue)
                query = query.Where(x =>
                    x.DepartmentId == request.DepartmentId);

            if (request.AssetId.HasValue)
                query = query.Where(x =>
                    x.AssetId == request.AssetId);

            if (request.IsReturned.HasValue)
                query = query.Where(x =>
                    (x.ReturnedAt != null) == request.IsReturned.Value);

            if (request.HasRequest.HasValue)
                query = query.Where(x =>(x.RequestId != null) == request.HasRequest.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var result = await query
                .OrderByDescending(x => x.AssignedAt)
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
                )).ToListAsync();

            var response = new PaginatedList<AssetAssignmentResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = result
            };

            return ResultT<PaginatedList<AssetAssignmentResponse>>.Success(response);
        }
    }
}
