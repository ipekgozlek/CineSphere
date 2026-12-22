using Microsoft.AspNetCore.Mvc;

namespace CineSphere.PresentationLayer.Areas.Admin.Controllers
{
    public class AdminMovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
