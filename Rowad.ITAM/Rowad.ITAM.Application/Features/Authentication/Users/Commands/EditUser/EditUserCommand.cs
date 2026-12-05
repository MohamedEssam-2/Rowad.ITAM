using MediatR;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Commands.EditUser
{
    public record EditUserCommand (string Id,string? FullName , bool? IsActive ):IRequest<ResultT<UserResponse>>
    {
    }
}
