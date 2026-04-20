namespace Project.Domain.Exceptions.Product
{
    public class InvalidDecreaseStockRequestBiggerThanCurrentStock : BaseException
    {
        public InvalidDecreaseStockRequestBiggerThanCurrentStock() : base("Decrease stock amount cannot bigger than current stock amount",400)
        {
        }
    }
}
