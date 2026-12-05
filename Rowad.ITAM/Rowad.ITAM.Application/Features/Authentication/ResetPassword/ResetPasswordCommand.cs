using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ResetPassword
{
    public record ResetPasswordCommand(string UserId , string Token , string NewPassword , string? ConfirmPassword = null)
        : IRequest<ResultT<ResetPasswordResponse>>
    {
    }
}
