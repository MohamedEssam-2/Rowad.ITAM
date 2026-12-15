
using FluentValidation;

namespace Rowad.ITAM.Application.Features.Asset.Commands.CreateAsset
{
    public class CreateAssetValidator : AbstractValidator<CreateAssetCommand>
    {
        public CreateAssetValidator()
        {
            RuleFor(x => x.AssetTag)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.SerialNumber)
                .MaximumLength(100);

            RuleFor(x => x.Model)
                .MaximumLength(100);

            RuleFor(x => x.Brand)
                .MaximumLength(100);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0);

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
                .IsInEnum();

            RuleFor(x => x.Status)
                .IsInEnum();

            RuleFor(x => x.Description)
                .MaximumLength(1000);
        }
    }
}
