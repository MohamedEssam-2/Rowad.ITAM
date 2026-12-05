using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Queries.Shared
{
    public record UserResponse(
    string Id,
    string FullName,
    string Email,
    bool EmailConfirmed,
    bool IsActive,
    IList<string> Roles);
    
}
