using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ConfirmEmailAsync
{
    public class ConfirmEmailValidatior : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailValidatior()
        {
            RuleFor(t => t.Token)
            .NotEmpty()
            .WithMessage("Token Is Required Here . ");

            RuleFor(u => u.UserId)
                .NotEmpty()
                .WithMessage("UserID Is Required Here .");
            


        }
    }
}
