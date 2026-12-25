using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment
{
    public class AssignAssetToDepartmentValidator: AbstractValidator<AssignAssetToDepartmentCommand>
    {
        public AssignAssetToDepartmentValidator()
        {
            RuleFor(x => x.DepartmentId)
                .GreaterThan(0)
                .WithMessage("Invalid department ID.");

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
