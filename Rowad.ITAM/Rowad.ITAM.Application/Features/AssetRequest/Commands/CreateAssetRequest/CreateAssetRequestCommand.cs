using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest
{
    public record CreateAssetRequestCommand (int CategoryId , string Reason, string? Notes) :IRequest<ResultT<CreateAssetRequestResponse>>;
   
}
