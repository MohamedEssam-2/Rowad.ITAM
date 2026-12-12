using MediatR;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAllAssetCategory;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.DeleteAssetCategory
{
    public record DeleteAssetCategoryCommand (int Id) : IRequest<ResultT<AssetCategoryCommandResponse>>;
}
