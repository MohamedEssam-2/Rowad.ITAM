using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation
{
    public record SendEmailConfirmationCommand(string Email):IRequest<Result>
    {
    }
}
