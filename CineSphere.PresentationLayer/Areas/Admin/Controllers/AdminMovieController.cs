using CineSphere.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineSphere.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly ICategoryService _categoryService;

        public AdminMovieController(IMovieService movieService, ICategoryService categoryService)
        {
            _movieService = movieService;
            _categoryService = categoryService;
        }

        public IActionResult MovieList()
        {
            var values = _movieService.TGetAll();
            return View(values);
        }
    }
}
