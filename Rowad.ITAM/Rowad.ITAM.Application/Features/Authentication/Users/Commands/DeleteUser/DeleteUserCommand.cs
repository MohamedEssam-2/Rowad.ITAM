using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(string UserId) :IRequest<ResultT<DeleteUserResponse>>
    {
    }
}
