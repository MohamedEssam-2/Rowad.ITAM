using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Enum;

public record ReturnAssetResponse
(
        int AssignmentId,
        AssignmentAssetResponse Asset,
        AssignmentEmployeeResponse? Employee,
        AssignmentDepartmentResponse? Department,
        DateTime ReturnedAt,
        AssetCondition ConditionAtReturn,
        string? ReturnNotes
);
