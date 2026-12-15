
using FluentValidation;

namespace Rowad.ITAM.Application.Features.Asset.Commands.UpdateAsset
{
    public class UpdateAssetCommandValidator : AbstractValidator<UpdateAssetCommand>
    {
        public UpdateAssetCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.AssetTag)
                .NotEmpty()
                .MaximumLength(50)
                .When(x => x.AssetTag != null);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200)
                .When(x => x.Name != null);

            RuleFor(x => x.SerialNumber)
                .MaximumLength(100)
                .When(x => x.SerialNumber != null);

            RuleFor(x => x.Model)
                .MaximumLength(100)
                .When(x => x.Model != null);

            RuleFor(x => x.Brand)
                .MaximumLength(100)
                .When(x => x.Brand != null);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .When(x => x.CategoryId.HasValue);

            RuleFor(x => x.PurchaseDate)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .When(x => x.PurchaseDate.HasValue);

            RuleFor(x => x.PurchasePrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PurchasePrice.HasValue);

            RuleFor(x => x.WarrantyExpiryDate)
                .GreaterThan(x => x.PurchaseDate)
                .When(x => x.WarrantyExpiryDate.HasValue
                        && x.PurchaseDate.HasValue);

            RuleFor(x => x.Condition)
                .IsInEnum()
                .When(x => x.Condition.HasValue);

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue);

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .When(x => x.Description != null);
        }
    }
}
