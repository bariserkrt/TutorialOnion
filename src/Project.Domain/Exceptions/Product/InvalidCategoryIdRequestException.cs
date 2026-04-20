namespace Project.Domain.Exceptions.Product
{
    public class InvalidCategoryIdRequestException : BaseException
    {
        public InvalidCategoryIdRequestException() : base("Request category Id cannot be zero or negative value",400)
        { 
        }
    }
}
