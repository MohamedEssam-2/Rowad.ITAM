using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Login
{
    public record LoginResponse(string UserId , string Email , string FullName ,string AccessToken , string RefreshToken)
    {
    }
}
