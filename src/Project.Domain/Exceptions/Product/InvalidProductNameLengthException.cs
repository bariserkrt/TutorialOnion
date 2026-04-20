namespace Project.Domain.Exceptions.Product
{
    public class InvalidProductNameLengthException : BaseException
    {
        public InvalidProductNameLengthException() : base("Invalid product name length",400)
        {
        }
    }
}
