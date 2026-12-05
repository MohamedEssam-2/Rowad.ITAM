using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId
{
    public class GetAllEmployeesByDepIdValidator : AbstractValidator<GetAllEmployeesByDepIdQuery>
    {
        public GetAllEmployeesByDepIdValidator()
        {
            RuleFor(e => e.Id)
            .NotEmpty()
            .WithMessage("Id Is Required Here .");
        }
    }
}
