using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Queris.Shared
{
    public record AssetRequestsResponse(
        int Id ,
        int EmployeeId,
        string EmployeeName,
        int CategoryId,
        string Reason,
        string? Notes,
        AssetRequestStatus Status,
        string? ReviewComment,
        DateTime RequestDate,
        string ? ReviewedBy,
        DateTime? ReviewedAt
        );
    
}
