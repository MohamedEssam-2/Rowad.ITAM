using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.RestoreDepartment
{
    public class RestoreDepartmentValidator :AbstractValidator<RestoreDepartmentCommand>
    {
        public RestoreDepartmentValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than 0.").NotEmpty().WithMessage("Id is required.");
        }
    }
}
