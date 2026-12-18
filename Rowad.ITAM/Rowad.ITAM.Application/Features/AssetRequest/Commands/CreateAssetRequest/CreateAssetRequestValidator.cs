using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest
{

    using FluentValidation;

    namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest
    {
        public class CreateAssetRequestValidator : AbstractValidator<CreateAssetRequestCommand>
        {
            public CreateAssetRequestValidator()
            {
                RuleFor(x => x.CategoryId)
                    .GreaterThan(0)
                    .WithMessage("Category ID must be greater than zero.");

                RuleFor(x => x.Reason)
                    .NotEmpty()
                    .WithMessage("Request reason is required.")
                    .MaximumLength(500)
                    .WithMessage("Request reason cannot exceed 500 characters.");

                RuleFor(x => x.Notes)
                    .MaximumLength(1000)
                    .WithMessage("Notes cannot exceed 1000 characters.");
            }
        }
    }

}
