using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee
{
    public class AssignAssetToEmployeeValidator: AbstractValidator<AssignAssetToEmployeeCommand>
    {
        public AssignAssetToEmployeeValidator()
        {
            RuleFor(x => x.RequestId)
                .GreaterThan(0)
                .WithMessage("Invalid request ID.");

            RuleFor(x => x.EmployeeId)
                .GreaterThan(0)
                .WithMessage("Invalid employee ID.");

            RuleFor(x => x.AssetId)
                .GreaterThan(0)
                .WithMessage("Invalid asset ID.");

            RuleFor(x => x.AssignmentNotes)
                .MaximumLength(500)
                .WithMessage("Assignment notes must not exceed 500 characters.");

            RuleFor(x => x.ConditionAtAssignment)
                .IsInEnum()
                .WithMessage("Invalid asset condition.");
        }
    }
}
