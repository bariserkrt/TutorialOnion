namespace Project.Domain.Exceptions.Product
{
    public class InvalidProductNameRequestException : BaseException
    {
        public InvalidProductNameRequestException() : base("Product name cannot be null or empty",400)
        {
        }
    }
}
