using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment
{
    public class CreateDepartmentValidator :AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentValidator()
        {
            RuleFor(d => d.Name)
                .MinimumLength(2)
                .MaximumLength(50)
                .NotEmpty()
                .WithMessage("Name Is Required Here .");

            RuleFor(d => d.Description)
                .MinimumLength(2)
                .MaximumLength(50);


            RuleFor(d => d.Code)
                .MinimumLength(2)
                .MaximumLength(50)
                .NotEmpty()
                .WithMessage("Code Is Required here .");

            RuleFor(d => d.IsActive)
                .NotEmpty()
                .WithMessage("IsActive Is Required Here .");
        }
    }
}
