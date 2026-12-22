using Microsoft.AspNetCore.Mvc;

namespace CineSphere.PresentationLayer.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
