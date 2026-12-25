using MediatR;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAssetRequestById.cs
{
    public record GetAssetRequestByIdQuery (int Id) : IRequest<ResultT<AssetRequestsResponse>>;

}
