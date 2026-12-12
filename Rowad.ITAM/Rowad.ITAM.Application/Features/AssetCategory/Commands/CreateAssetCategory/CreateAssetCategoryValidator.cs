using FluentValidation;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssestCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssetCategory
{
    public class CreateAssetCategoryValidator : AbstractValidator<CreateAssetCategoryCommand>
    {
        public CreateAssetCategoryValidator()
        {
            RuleFor(x => x.Name).MinimumLength(1).MaximumLength(100).NotEmpty().WithMessage("Name Is Required");
            RuleFor(x => x.IsActive).NotEmpty().WithMessage("IsActive Is Required");
        }
    }
}
