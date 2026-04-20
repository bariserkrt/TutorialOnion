using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class NullUpdateCategoryDtoException : BaseException
    {
        public NullUpdateCategoryDtoException() : base("Update category is cannot be null",400)
        {
        }
    }
}
