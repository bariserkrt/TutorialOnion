using Project.Domain.Exceptions;

namespace Project.Application.Exceptions
{
    public class NullCreateProductDto : BaseException
    {
        public NullCreateProductDto() : base("Create product is cannot be null",400)
        {

        }
    }
}
