using CineSphere.BusinessLayer.Abstract;
using CineSphere.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        public IActionResult CreateMovie()
        {
            ViewBag.Categories = _categoryService.TGetAll()
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName)
                .Select(x => new SelectListItem
                {
                    Text = x.CategoryName,
                    Value = x.CategoryId.ToString()
                }).ToList();

            return View();
        }
        [HttpPost]
        public IActionResult CreateMovie(Movie movie)
        {
            _movieService.TCreate(movie);
            return RedirectToAction("MovieList");
        }
        public IActionResult MovieListWithCategory()
        { 
         var values = _movieService.TGetAllMoviesWithCategory();
            return View(values);
        }
    }
}
