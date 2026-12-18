using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.RejectAssetRequest
{
    public class RejectAssetRequestValidator : AbstractValidator<RejectAssetRequestCommand>
    {
        public RejectAssetRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Asset request ID must be greater than zero.");

            RuleFor(x => x.ReviewComment)
                .MaximumLength(1000)
                .WithMessage("Review comment cannot exceed 1000 characters.");
        }
    }
}
