using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments
{
    public record AssetAssignmentResponse(
        int Id,
        AssignmentAssetResponse Asset,
        AssignmentEmployeeResponse? Employee,
        AssignmentDepartmentResponse? Department,
        AssignmentRequestResponse? Request,
        string AssignedById,
        DateTime AssignedAt,
        DateTime? ReturnedAt,
        AssetCondition ConditionAtAssignment,
        AssetCondition? ConditionAtReturn,
        string? AssignmentNotes,
        string? ReturnNotes
    );

    public record AssignmentAssetResponse(
        int Id,
        string Name,
        string AssetTag
    );

    public record AssignmentEmployeeResponse(
        int Id,
        string FullName
    );

    public record AssignmentDepartmentResponse(
        int Id,
        string Name
    );

    public record AssignmentRequestResponse(
        int Id,
        AssetRequestStatus Status
    );
}
