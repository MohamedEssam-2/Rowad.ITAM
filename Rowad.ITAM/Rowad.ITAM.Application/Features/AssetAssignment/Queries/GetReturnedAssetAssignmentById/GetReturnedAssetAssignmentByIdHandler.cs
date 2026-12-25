using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetReturnedAssetAssignmentById
{
    public class GetReturnedAssetAssignmentByIdHandler(IApplicationDbContext _context) : IRequestHandler<GetReturnedAssetAssignmentByIdQuery,ResultT<AssetAssignmentResponse>>
    {
        public async Task<ResultT<AssetAssignmentResponse>> Handle(GetReturnedAssetAssignmentByIdQuery request,CancellationToken cancellationToken)
        {
            var assignment = await _context.AssetAssignments
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.ReturnedAt != null)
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

                )).FirstOrDefaultAsync(cancellationToken);

            if (assignment == null)
            {
                return ResultT<AssetAssignmentResponse>.Failure(
                    "Returned asset assignment was not found.",
                    ErrorType.NotFound);
            }

            return ResultT<AssetAssignmentResponse>.Success(assignment);
        }
    }
}
