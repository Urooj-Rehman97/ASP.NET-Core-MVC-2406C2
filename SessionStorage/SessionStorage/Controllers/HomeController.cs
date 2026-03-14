using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SessionStorage.Models;
using Microsoft.AspNetCore.Http;


namespace SessionStorage.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {

           return View();
        }

        public IActionResult About()
        {
            if(HttpContext.Session.GetString("username") != null)
            {
                ViewBag.name = HttpContext.Session.GetString("username");
                return View();
            }
            return View();
         

        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Login()
        {
            HttpContext.Session.SetString("username", "Abc");
            return RedirectToAction("Index");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("username");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
