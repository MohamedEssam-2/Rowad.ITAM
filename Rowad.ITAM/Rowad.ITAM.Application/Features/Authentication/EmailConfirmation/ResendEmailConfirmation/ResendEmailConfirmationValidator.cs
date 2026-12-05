using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ResendEmailConfirmation
{
    public class ResendEmailConfirmationValidator : AbstractValidator<ResendEmailConfirmationCommand>
    {
        public ResendEmailConfirmationValidator()
        {
            RuleFor(e => e.Email)
            .EmailAddress()
            .NotEmpty()
            .WithMessage("Email is Required");
        }
    }
}
