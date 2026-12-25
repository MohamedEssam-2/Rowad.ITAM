using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAssetHistory
{
    public class GetAssetHistoryQueryHandler(IApplicationDbContext _context) : IRequestHandler<GetAssetHistoryQuery,ResultT<PaginatedList<AssetHistoryResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetHistoryResponse>>> Handle(GetAssetHistoryQuery request,CancellationToken cancellationToken)
        {
            var assetExists = await _context.Assets.AnyAsync(x => x.Id == request.Id, cancellationToken);

            if (!assetExists)
            {
                return ResultT<PaginatedList<AssetHistoryResponse>>
                    .Failure("Asset was not found.", ErrorType.NotFound);
            }

            var query = _context.AssetAssignments
                .AsNoTracking()
                .Where(x => x.AssetId == request.Id);

            var totalCount = await query.CountAsync(cancellationToken);

            var history = await query
                .OrderByDescending(x => x.AssignedAt)
                .ThenByDescending(x => x.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new AssetHistoryResponse(
                    x.Id,

                    x.AssignedById,
                    x.AssignedAt,
                    x.ReturnedAt,
                    x.ConditionAtAssignment,
                    x.ConditionAtReturn,
                    x.AssignmentNotes,
                    x.ReturnNotes,

                    x.EmployeeId,
                    x.Employee != null
                        ? x.Employee.User.FullName
                        : null,

                    x.DepartmentId,
                    x.Department != null
                        ? x.Department.Name
                        : null
                ))
                .ToListAsync(cancellationToken);

            var response = new PaginatedList<AssetHistoryResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = history
            };

            return ResultT<PaginatedList<AssetHistoryResponse>>
                .Success(response);
        }
    }
}
