using MediatR;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAssetCategoryById
{
    public record GetAssetCategoryByIdQuery (int Id) : IRequest<ResultT<AssetCategoryResponse>>
    {
    }
}
