using MediatR;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Queries.GetAssetById
{
    public record GetAssetByIdQuery (int Id ) : IRequest<ResultT<AssetResponse>>;
    
}
