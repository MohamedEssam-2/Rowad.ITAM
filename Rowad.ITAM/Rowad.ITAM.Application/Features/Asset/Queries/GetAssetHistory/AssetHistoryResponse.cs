using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAssetHistory
{
    public record AssetHistoryResponse(
          int AssignmentId,

          // Assignment
          string AssignedById,
          DateTime AssignedAt,
          DateTime? ReturnedAt,
          AssetCondition ConditionAtAssignment,
          AssetCondition? ConditionAtReturn,
          string? AssignmentNotes,
          string? ReturnNotes,

          // Employee
          int? EmployeeId,
          string? EmployeeName,

          // Department
          int? DepartmentId,
          string? DepartmentName
      );
}
