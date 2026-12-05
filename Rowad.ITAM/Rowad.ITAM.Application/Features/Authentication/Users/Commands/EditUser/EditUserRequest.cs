using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Commands.EditUser
{
    public record EditUserRequest (string? FullName , bool? IsActive);
   
}
