using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project.Application.Dtos.Product;
using Project.Application.Exceptions;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.Services;
using Project.Domain.Exceptions;
using Project.Presentation.Extension;
using Project.Presentation.Models;

namespace Project.Presentation.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IValidator<CreateProductDTO> _createDtoValidator;
        private readonly IValidator<UpdateProductDTO> _updateDtoValidator;


        public ProductController(IProductService productService, ICategoryService categoryService, IValidator<CreateProductDTO> createDtoValidator, IValidator<UpdateProductDTO> updateDtoValidator)
        {
            _productService = productService;
            _categoryService = categoryService;
            _createDtoValidator = createDtoValidator;
            _updateDtoValidator = updateDtoValidator;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken,int page = 1,int pageSize = 5)
        {
            var products = await _productService.GetPagedAsync(page, pageSize,cancellationToken,order: product => product.Id);

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var categories = await _categoryService.GetCategoryDetailDTOsAsync(cancellationToken);

            CreateProductPageViewModel vm = new CreateProductPageViewModel
            {
                Categories = categories.Select
                (
                    category => new SelectListItem
                    {
                        Value = category.Id.ToString(),
                        Text = category.Name
                    }
                ).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDTO CreateDto,CancellationToken cancellationToken)
        {
            var validator = await _createDtoValidator.ValidateAsync(CreateDto);
            if (!validator.IsValid)
            {
                validator.AddToModelState(this.ModelState, "CreateDto");

                var categories = await _categoryService.GetCategoryDetailDTOsAsync(cancellationToken);

                return View(new CreateProductPageViewModel
                {
                    Categories = categories.Select(category => new SelectListItem { Text = category.Name, Value = category.Id.ToString() }).ToList(),
                    CreateDto = CreateDto
                });
            }
            try
            {
                await _productService.CreateProductAsync(CreateDto);
                return RedirectToAction("Index");

            }
            catch (BaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                var categories = await _categoryService.GetCategoryDetailDTOsAsync(cancellationToken);

                return View(new CreateProductPageViewModel
                {
                    Categories = categories.Select(category => new SelectListItem { Text = category.Name, Value = category.Id.ToString() }).ToList(),
                    CreateDto = CreateDto
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productService.GetProductDetailDTOAsync(id, cancellationToken);
                return View(product);
            }
            catch (BaseException)
            {
                return View("ProductNotFound");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken cancellationToken)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }
            catch (BaseException)
            {
                return View("ProductNotFound");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id,CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productService.GetProductDetailDTOAsync(id, cancellationToken);
                var categories = await _categoryService.GetCategoryDetailDTOsAsync(cancellationToken);

                UpdateProductPageViewModel vm = new UpdateProductPageViewModel
                {
                    Categories = categories.Select
                    (
                        category => new SelectListItem
                        {
                            Text = category.Name,
                            Value = category.Id.ToString(),
                        }
                    ).ToList(),

                    UpdateDto = new UpdateProductDTO
                    {
                        Price = product.Price,
                        Name = product.Name,
                        Id = product.Id,
                        Stock = product.Stock,
                        CategoryId = product.CategoryId,
                    }
                };

                return View(vm);
            }
            catch (BaseException)
            {
                return View("ProductNotFound");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductDTO UpdateDto,CancellationToken cancellationToken)
        {
            var validator = await _updateDtoValidator.ValidateAsync(UpdateDto, cancellationToken);

            if (!validator.IsValid)
            {
                validator.AddToModelState(this.ModelState, "UpdateDto");
                var categories = await _categoryService.GetCategoryDetailDTOsAsync(cancellationToken);
                return View(new UpdateProductPageViewModel
                {
                    Categories = categories.Select(category => new SelectListItem { Text = category.Name, Value = category.Id.ToString() }).ToList(),
                    UpdateDto = UpdateDto
                });
            }

            try
            {
                await _productService.UpdateProductAsync(UpdateDto, cancellationToken);
                return RedirectToAction("Index");
            }
            catch (BaseException)
            {
                return View("ProductNotFound");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id,CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productService.GetProductDetailDTOAsync(id, cancellationToken);
                return View(product);
            }
            catch (BaseException)
            {
                return View("ProductNotFound");
            }
        }
    }
}
