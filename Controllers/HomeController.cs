using Microsoft.AspNetCore.Mvc;

namespace ProjectEventBooking.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}