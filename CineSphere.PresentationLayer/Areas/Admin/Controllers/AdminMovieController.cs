using CineSphere.BusinessLayer.Abstract;
using CineSphere.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FluentValidation;

namespace CineSphere.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly ICategoryService _categoryService;
        private readonly IValidator<Movie> _movieValidator;

        public AdminMovieController(IMovieService movieService, ICategoryService categoryService, IValidator<Movie> movieValidator)
        {
            _movieService = movieService;
            _categoryService = categoryService;
            _movieValidator = movieValidator;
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
        [ValidateAntiForgeryToken]
        public IActionResult CreateMovie(Movie movie)
        {
            try
            {
                _movieService.TCreate(movie);
                TempData["Success"] = $"\"{movie.MovieTitle}\" kataloğa eklendi.";
                return RedirectToAction("MovieList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                ViewBag.Categories = _categoryService.TGetAll()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.CategoryName)
                    .Select(x => new SelectListItem { Text = x.CategoryName, Value = x.CategoryId.ToString() })
                    .ToList();
                return View(movie);
            }
        }
        public IActionResult MovieListWithCategory()
        { 
         var values = _movieService.TGetAllMoviesWithCategory();
            return View(values);
        }
    }
}
