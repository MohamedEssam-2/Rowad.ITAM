using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ResetPassword
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidator()
        {
            RuleFor(u => u.UserId)
            .NotEmpty()
            .WithMessage("UserId Is Required .");

            RuleFor(u => u.Token)
            .NotEmpty()
            .WithMessage("Token Is Required .");

            RuleFor(u => u.NewPassword)
             .NotEmpty()
             .WithMessage("Password Is Required .")
             .MinimumLength(8).WithMessage("Password must be at least 8 characters")
             .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
             .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
             .Matches("[0-9]").WithMessage("Password must contain at least one digit")
             .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");

            RuleFor(u => u.ConfirmPassword)
             .Equal(p => p.NewPassword)
             .WithMessage("Passwords do not match.");
        }
    }
}
