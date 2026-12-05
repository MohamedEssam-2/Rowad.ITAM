using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Queries.GetUserById
{
    public class GetUserByIdValidator :AbstractValidator<GetUserByIdQuery>
    {
        public GetUserByIdValidator()
        {
            RuleFor(u => u.Id).NotEmpty().WithMessage("Id Is Required .");
        }
    }
}
