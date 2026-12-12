using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared
{
    public record AssetCategoryCommandResponse (string msg ,int Id, string Name, string? Description, bool IsActive , bool IsDeleted);
}
