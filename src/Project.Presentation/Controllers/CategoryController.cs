using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Dtos.Category;
using Project.Application.Interfaces.Services;
using Project.Domain.Exceptions;
using Project.Presentation.Extension;

namespace Project.Presentation.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IValidator<CreateCategoryDTO> _createDtoValidator;
        private readonly IValidator<UpdateCategoryDTO> _updateDtoValidator;
        public CategoryController(ICategoryService service, IValidator<UpdateCategoryDTO> updateDtoValidator, IValidator<CreateCategoryDTO> createDtoValidator)
        {
            _categoryService = service;
            _updateDtoValidator = updateDtoValidator;
            _createDtoValidator = createDtoValidator;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken, int page = 1,int pageSize = 5)
        {
            var categories = await _categoryService.GetPagedAsync(page, pageSize,cancellationToken,order : category => category.Id);
            return View(categories);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDTO dto,CancellationToken cancellationToken)
        {
            var validator = await _createDtoValidator.ValidateAsync(dto,cancellationToken);

            if (!validator.IsValid)
            {
                validator.AddToModelState(this.ModelState, "dto");
                return View(dto);
            }

            try
            {
                await _categoryService.CreateCategoryAsync(dto, cancellationToken);
                return RedirectToAction("Index");
            }
            catch (BaseException)
            {

                return View("CategoryNotFound");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
        {
            try
            {
                var category = await _categoryService.GetDetailCategoryDTOAsync(id, cancellationToken);
                return View(category);
            }
            catch (BaseException)
            {

                return View("CategoryNotFound");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken cancellationToken)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id, cancellationToken);
                return RedirectToAction("Index");
            }
            catch (BaseException)
            {

                return View("CategoryNotFound");
            }
        }


        [HttpGet]
        public async Task<IActionResult> Update(int id,CancellationToken cancellationToken)
        {
            try
            {
                var category = await _categoryService.GetDetailCategoryDTOAsync(id, cancellationToken);
                return View(new UpdateCategoryDTO
                {
                    Id = category.Id,
                    Name = category.Name,
                });
            }
            catch (BaseException)
            {
                return View("CategoryNotFound");
            }
        }


        [HttpPost]
        public async Task<IActionResult> Update(UpdateCategoryDTO dto,CancellationToken cancellationToken)
        {
            var validator = await _updateDtoValidator.ValidateAsync(dto,cancellationToken);

            if (!validator.IsValid)
            {
                validator.AddToModelState(this.ModelState, "dto");
                return View(dto);
            }
            try
            {
                await _categoryService.UpdateCategoryAsync(dto, cancellationToken);
                return RedirectToAction("Index");
            }
            catch (BaseException)
            {
                return View("CategoryNotFound");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id,CancellationToken cancellationToken)
        {
            try
            {
                var category = await _categoryService.GetDetailCategoryDTOAsync(id, cancellationToken);
                return View(category);
            }
            catch (BaseException)
            {
                return View("CategoryNotFound");
            }
        }
    }
}
