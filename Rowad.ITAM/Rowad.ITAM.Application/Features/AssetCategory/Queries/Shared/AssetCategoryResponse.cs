using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared
{
    public record AssetCategoryResponse( int Id,string Name, string? Description, bool IsActive , bool IsDeleted)
    {
    }
}
