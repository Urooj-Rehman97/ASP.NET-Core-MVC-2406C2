using Microsoft.AspNetCore.Mvc;

namespace Basic.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
