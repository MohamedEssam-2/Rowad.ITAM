using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.ReturnAssetByEmployee
{
    public class ReturnAssetValidator : AbstractValidator<ReturnAssetCommand>
    {
        public ReturnAssetValidator()
        {
            RuleFor(x => x.AssignmentId)
              .GreaterThan(0)
              .WithMessage("Invalid Assignment ID.");

            RuleFor(x => x.ReturnNotes)
              .MaximumLength(500)
              .WithMessage("Assignment notes must not exceed 500 characters.");

            RuleFor(x => x.ConditionAtReturn)
                .IsInEnum()
                .WithMessage("Invalid asset condition.");
        }
    }
}
