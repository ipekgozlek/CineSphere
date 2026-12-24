using CineSphere.BusinessLayer.Abstract;
using CineSphere.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CineSphere.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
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
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _categoryService.TCreate(category);
            return RedirectToAction("CategoryList");
        }

    }
}
