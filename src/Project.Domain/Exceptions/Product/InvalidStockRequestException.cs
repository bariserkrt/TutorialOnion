namespace Project.Domain.Exceptions.Product
{
    public class InvalidStockRequestException : BaseException
    {
        public InvalidStockRequestException() : base("Stock cannot be negative value",400)
        {
        }
    }
}
