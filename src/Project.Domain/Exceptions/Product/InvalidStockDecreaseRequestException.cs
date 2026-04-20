namespace Project.Domain.Exceptions.Product
{
    public class InvalidStockDecreaseRequestException : BaseException
    {
        public InvalidStockDecreaseRequestException() : base("Decrase stock amount cannot be negative or zero value",400)
        {
        }
    }
}
