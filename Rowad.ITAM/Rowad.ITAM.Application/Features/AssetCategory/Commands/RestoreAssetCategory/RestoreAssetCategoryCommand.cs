using MediatR;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.RestoreAssetCategory
{
    public record RestoreAssetCategoryCommand (int Id) : IRequest<ResultT<AssetCategoryCommandResponse>>;
}
