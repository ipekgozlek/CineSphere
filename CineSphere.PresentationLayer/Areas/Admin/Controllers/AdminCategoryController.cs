using CineSphere.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineSphere.PresentationLayer.Areas.Admin.Controllers
{
    public class AdminCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult CategoryList()
        {
            var values = _categoryService.TGetAll();
            return View(values);
        }
    }
}
