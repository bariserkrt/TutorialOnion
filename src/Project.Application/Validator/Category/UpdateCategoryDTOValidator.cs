using FluentValidation;
using Project.Application.Dtos.Category;

namespace Project.Application.Validator.Category
{
    public class UpdateCategoryDTOValidator : AbstractValidator<UpdateCategoryDTO>
    {
        public UpdateCategoryDTOValidator()
        {
            RuleFor(category => category.Name).NotEmpty().NotNull().WithMessage("Category name is cannot be null or empty");
        }
    }
}
