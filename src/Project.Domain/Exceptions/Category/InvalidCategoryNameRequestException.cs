using Project.Domain.Exceptions;

namespace Project.Domain.Exceptions.Category
{
    public class InvalidCategoryNameRequestException : BaseException
    {
        public InvalidCategoryNameRequestException() : base("Category Name is not valid", 400)
        {

        }
    }
}
