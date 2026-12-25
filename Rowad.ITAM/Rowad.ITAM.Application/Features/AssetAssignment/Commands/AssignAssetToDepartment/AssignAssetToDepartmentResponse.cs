using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment
{
    public record AssignAssetToDepartmentResponse
    (
    int AssignmentId,
    DateTime AssignedAt,
    string AssignedById,
    string? AssignmentNotes,

    //Department
    int DepartmentId,
    string DepartmentName,
    string Code,
    string? Description,
    bool IsActive,

    // Asset
    int AssetId,
    string AssetName,
    string AssetTag,
    string? SerialNumber,
    int CategoryId,
    string? Model,
    string? Brand,
    AssetCondition ConditionAtAssignment,
    DateTime? PurchaseDate,
    decimal? PurchasePrice,
    DateTime? WarrantyExpiryDate);
        
}
