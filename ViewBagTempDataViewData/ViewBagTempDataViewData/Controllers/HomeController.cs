using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ViewBagTempDataViewData.Models;

namespace ViewBagTempDataViewData.Controllers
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
            ViewData["name"] = "Urooj Rehman";
            string[] courses = { "Angular", "C#", "ASP.NET"};
            ViewData["courses"] = courses;

            ViewData["upcoming"] = new List<String>(){ 
                "Azure",
                "Agile",
                "Dart",
                "Flutter"
            };

            ViewBag.pastCourses = new List<String>()
            {
                "PHP",
                "Laravel",
                "MySQL"
            };

            TempData["sub"] = "ASP.NET CORE MVC";
            TempData.Keep();
            return View();
        }

        public IActionResult Privacy()
        {
            TempData.Keep("sub");

            return View();
        }
        public IActionResult About()
        {

            return View();
        }

  

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
