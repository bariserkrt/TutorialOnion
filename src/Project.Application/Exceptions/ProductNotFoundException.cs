using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class ProductNotFoundException : BaseException
    {
        public ProductNotFoundException() : base("Product Not Found",404)
        {

        }
    }
}
