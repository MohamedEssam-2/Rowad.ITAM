using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(e => e.Email)
            .EmailAddress()
            .NotEmpty()
            .WithMessage("Email is Required");

            RuleFor(e => e.Password)
            .NotEmpty()
            .WithMessage("Password Is Required ");
        }
    }
}
