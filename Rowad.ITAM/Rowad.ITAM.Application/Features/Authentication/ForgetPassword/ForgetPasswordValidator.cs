using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ForgetPassword
{
    public class ForgetPasswordValidator:AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordValidator()
        {
            RuleFor(e => e.Email)
            .EmailAddress()
            .NotEmpty()
            .WithMessage("Email Is Required .");
        }
    }
}
