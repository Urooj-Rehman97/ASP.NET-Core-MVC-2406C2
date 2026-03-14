using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ModelsInASP.Models;

namespace ModelsInASP.Controllers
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
            var students = new List<Student>()
            {
                new Student() {Id = 123, Name ="Abc", Email = "abc@gmail.com"},
                new Student() {Id =124, Name = "Xyz", Email = "xyz@gmail.com"}
            };

            //ViewBag.Std = students;
            ViewData["std"] = students;
            return View(students);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Form()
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
