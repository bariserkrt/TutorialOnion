using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class NullUpdateProductDto : BaseException
    {
        public NullUpdateProductDto() : base("Update product is cannot be null",400)
        {
        }
    }
}
