using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation
{
    public class SendEmailConfirmationValidator : AbstractValidator<SendEmailConfirmationCommand>
    {
        public SendEmailConfirmationValidator()
        {
            RuleFor(e => e.Email)
            .EmailAddress()
            .NotEmpty()
            .WithMessage("Email Is Required .");
        }
    }
}
