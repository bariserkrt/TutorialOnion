using Microsoft.AspNetCore.Mvc.Rendering;
using Project.Application.Dtos.Product;

namespace Project.Presentation.Models
{
    public class UpdateProductPageViewModel
    {
        public UpdateProductDTO UpdateDto { get; set; }
        public IReadOnlyList<SelectListItem> Categories { get; set; }
    }
}
