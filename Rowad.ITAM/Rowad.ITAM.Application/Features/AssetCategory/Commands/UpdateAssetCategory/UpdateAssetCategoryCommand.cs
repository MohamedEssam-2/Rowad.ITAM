using MediatR;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory
{
    public record UpdateAssetCategoryCommand (int Id , string? Name , string? Description ,bool? IsActive ) : IRequest<ResultT<AssetCategoryCommandResponse>>
    {
    }
}
