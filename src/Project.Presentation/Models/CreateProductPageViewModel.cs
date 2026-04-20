using Microsoft.AspNetCore.Mvc.Rendering;
using Project.Application.Dtos.Product;

namespace Project.Presentation.Models
{
    public class CreateProductPageViewModel
    {
        public CreateProductDTO CreateDto { get; set; }
        public IReadOnlyList<SelectListItem> Categories { get; set; }
    }
}
