using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.MyAssignments
{
    public class GetMyAssignmentsQueryHandler (IApplicationDbContext _context, ICurrentUserService _currentUser)
           : IRequestHandler<GetMyAssignmentsQuery, ResultT<PaginatedList<AssetAssignmentResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetAssignmentResponse>>> Handle(GetMyAssignmentsQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return ResultT<PaginatedList<AssetAssignmentResponse>>.Failure("User is not authorized.", ErrorType.Unauthorized);

            var employee = await _context.EmployeeProfile
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (employee == null)
                return ResultT<PaginatedList<AssetAssignmentResponse>>.Failure("Employee profile not found.", ErrorType.NotFound);

            var query = _context.AssetAssignments
                .AsNoTracking()
                .Where(x => x.EmployeeId == employee.Id);

            if (request.IsReturned.HasValue)
            {
                query = query.Where(x =>
                    (x.ReturnedAt != null) == request.IsReturned.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var assignments = await query
                .OrderByDescending(x => x.AssignedAt)
                .ThenByDescending(x => x.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new AssetAssignmentResponse(
                    x.Id,
                    new AssignmentAssetResponse(
                        x.Asset.Id,
                        x.Asset.Name,
                        x.Asset.AssetTag),
                    x.Employee != null
                        ? new AssignmentEmployeeResponse(
                            x.Employee.Id,
                            x.Employee.User.FullName)
                        : null,
                    x.Department != null
                        ? new AssignmentDepartmentResponse(
                            x.Department.Id,
                            x.Department.Name)
                        : null,
                    x.Request != null
                        ? new AssignmentRequestResponse(
                            x.Request.Id,
                            x.Request.Status)
                        : null,
                    x.AssignedById,
                    x.AssignedAt,
                    x.ReturnedAt,
                    x.ConditionAtAssignment,
                    x.ConditionAtReturn,
                    x.AssignmentNotes,
                    x.ReturnNotes
                ))
                .ToListAsync(cancellationToken);

            var response = new PaginatedList<AssetAssignmentResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = assignments
            };

            return ResultT<PaginatedList<AssetAssignmentResponse>>.Success(response);
        }
    }
}
