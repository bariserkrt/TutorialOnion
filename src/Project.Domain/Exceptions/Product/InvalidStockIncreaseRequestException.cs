namespace Project.Domain.Exceptions.Product
{
    public class InvalidStockIncreaseRequestException : BaseException
    {
        public InvalidStockIncreaseRequestException() : base("Increase stock amount cannot be negative or zero value",400)
        {
        }
    }
}
