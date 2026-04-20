using FluentValidation;
using Project.Application.Dtos.Category;

namespace Project.Application.Validator.Category
{
    public class CreateCategoryDTOValidator : AbstractValidator<CreateCategoryDTO>
    {
        public CreateCategoryDTOValidator()
        {
            RuleFor(category => category.Name).NotEmpty().NotNull().WithMessage("Category name is cannot be null or empty");
        }
    }
}
