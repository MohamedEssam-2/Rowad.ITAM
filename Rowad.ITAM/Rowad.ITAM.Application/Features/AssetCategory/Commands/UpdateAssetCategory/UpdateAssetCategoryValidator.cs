using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory
{
    public class UpdateAssetCategoryValidator : AbstractValidator<UpdateAssetCategoryCommand>
    {
        public UpdateAssetCategoryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than 0.").NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).MinimumLength(1).MaximumLength(100);
            RuleFor(x => x.Description).MinimumLength(1).MaximumLength(100);
        }
    }
}
