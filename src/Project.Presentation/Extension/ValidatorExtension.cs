using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Project.Presentation.Extension
{
    public static class ValidatorExtension
    {
        public static void AddToModelState(this ValidationResult result,ModelStateDictionary modelState,string prefix="")
        {
            foreach (var item in result.Errors)
            {
                modelState.AddModelError($"{prefix}.{item.PropertyName}",item.ErrorMessage);
            }
        }
    }
}
