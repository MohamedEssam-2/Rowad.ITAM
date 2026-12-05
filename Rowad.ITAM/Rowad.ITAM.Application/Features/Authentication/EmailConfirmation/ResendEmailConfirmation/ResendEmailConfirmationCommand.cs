using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ResendEmailConfirmation
{
    public record ResendEmailConfirmationCommand (string Email) : IRequest<Result>
    {
    }
}
