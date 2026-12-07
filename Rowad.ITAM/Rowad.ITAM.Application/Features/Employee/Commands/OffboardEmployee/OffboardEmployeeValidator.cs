using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee
{
    public class OffboardEmployeeValidator :AbstractValidator<OffboardEmployeeCommand>
    {
        public OffboardEmployeeValidator()
        {
            RuleFor(e => e.Id).GreaterThan(0).NotEmpty().WithMessage("Id Is Required .");
        }
    }
}
