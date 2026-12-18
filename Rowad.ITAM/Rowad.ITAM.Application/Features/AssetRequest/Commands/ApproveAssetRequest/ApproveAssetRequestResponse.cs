using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.ApproveAssetRequest
{
    public record ApproveAssetRequestResponse(
      string Message,
      int Id,
      AssetRequestStatus Status,
      string? ReviewComment,
      string ReviewedBy,
      DateTime? ReviewedAt
  );
}
