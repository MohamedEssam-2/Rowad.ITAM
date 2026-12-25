using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee
{
    public record AssignAssetToEmployeeResponse (
   int AssignmentId,
    DateTime AssignedAt,
    string AssignedById,
    string? AssignmentNotes,

    // Employee
    int EmployeeId,
    string EmployeeName,
    string EmployeeNumber,
    string? JobTitle,
    DateTime? HireDate,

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
    DateTime? WarrantyExpiryDate,

    // Optional Request
    int? RequestId,
    DateTime? RequestDate,
    AssetRequestStatus? RequestStatus
);

}
