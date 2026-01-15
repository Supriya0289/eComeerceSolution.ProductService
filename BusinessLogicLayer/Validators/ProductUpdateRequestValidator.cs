
using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;

namespace eCommerce.BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(temp => temp.ProductID).NotEmpty().WithMessage("Product Id Cannot be Blank");
        RuleFor(temp => temp.ProductName).NotEmpty().WithMessage("ProductName Cannot be Blank");
        RuleFor(temp => temp.Category).IsInEnum().WithMessage("Category should be filled");
        RuleFor(temp => temp.UnitPrice).InclusiveBetween(0, double.MaxValue).WithMessage("Unit Price should between 0 to {double.MaxValue}");
        RuleFor(temp => temp.QuantityInStock).InclusiveBetween(0, int.MaxValue).WithMessage("Quantity In Stock should between 0 to {double.MaxValue}");
    }

}
