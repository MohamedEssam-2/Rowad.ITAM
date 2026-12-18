using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest
{
    public record CreateAssetRequestResponse (string msg ,int Id , int CategoryId , string Reason , string? Notes , DateTime RequestDate, AssetRequestStatus  Status);
    
}
