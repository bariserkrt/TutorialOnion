using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class CategoryNotFoundException : BaseException
    {
        public CategoryNotFoundException() : base("Category Not Found",404)
        {
        }
    }
}
