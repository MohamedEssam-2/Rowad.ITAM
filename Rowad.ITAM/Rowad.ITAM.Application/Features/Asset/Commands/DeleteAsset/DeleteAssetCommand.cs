using MediatR;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Commands.DeleteAsset
{
    public record DeleteAssetCommand (int Id): IRequest<ResultT<AssetResponse>>;
}
