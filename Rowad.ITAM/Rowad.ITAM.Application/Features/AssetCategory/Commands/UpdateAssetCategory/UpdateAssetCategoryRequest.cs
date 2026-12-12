using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory
{
    public record UpdateAssetCategoryRequest(string? Name, string? Description, bool? IsActive);
    
}
