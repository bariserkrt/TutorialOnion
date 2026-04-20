namespace Project.Domain.Exceptions.Product
{
    public class InvalidPriceRequestException : BaseException
    {
        public InvalidPriceRequestException() : base("Price cannot be negative value",400)
        {

        }
    }
}
