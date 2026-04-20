using FluentValidation;
using Project.Application.Dtos.Product;

namespace Project.Application.Validator.Product
{
    public class CreateProductDTOValidator : AbstractValidator<CreateProductDTO>
    {
        public CreateProductDTOValidator()
        {
            RuleFor(dto => dto.Name).NotEmpty().WithMessage("Product name cannot be empty").MaximumLength(100).WithMessage("Product name cannot more than 100 characters");
            RuleFor(dto => dto.Price).GreaterThan(0).WithMessage("Product price bigger than zero");
            RuleFor(dto => dto.Stock).GreaterThanOrEqualTo(0).WithMessage("Product stock amount cannot be negative value");

        }
    }
}
