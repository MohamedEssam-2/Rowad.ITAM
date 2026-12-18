using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.ApproveAssetRequest
{
    public record ApproveAssetRequestCommand(
     int Id,
     string? ReviewComment
 ) : IRequest<ResultT<ApproveAssetRequestResponse>>;

}
