using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CancelAssetRequest
{
    public record CancelAssetRequestCommand(int Id) : IRequest<ResultT<CancelAssetRequestResponse>>;

}
