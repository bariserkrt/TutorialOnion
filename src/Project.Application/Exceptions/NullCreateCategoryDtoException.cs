using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class NullCreateCategoryDtoException : BaseException
    {
        public NullCreateCategoryDtoException() : base("Create category is cannot be null",400)
        {

        }
    }
}
