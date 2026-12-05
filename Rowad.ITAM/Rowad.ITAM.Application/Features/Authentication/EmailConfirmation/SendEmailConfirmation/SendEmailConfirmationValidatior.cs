using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation
{
    public class SendEmailConfirmationValidatior : AbstractValidator<SendEmailConfirmationCommand>
    {
        public SendEmailConfirmationValidatior()
        {
            RuleFor(e => e.Email)
            .EmailAddress()
            .NotEmpty()
            .WithMessage("Email Is Required .");
        }
    }
}
