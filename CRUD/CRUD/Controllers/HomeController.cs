using System.Diagnostics;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        readonly Crud2406c2Context db;

        public HomeController(Crud2406c2Context db)
        {
            this.db = db;
        }


        //display Users
        [HttpGet]
        public IActionResult Index()
        {
            
            return View(db.UserData.ToList());
        }

        //Insert New User
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(UserDatum myuser)
        {
           db.UserData.Add(myuser);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //Update User
        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var row = db.UserData.Find(Id);
            return View(row);
        }

        [HttpPost]
        public IActionResult Edit(UserDatum user)
        {
            db.Update(user);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        //Delete User
        [HttpGet]
        public IActionResult Delete(int Id)
        {
            var row = db.UserData.Find(Id);
            return View(row);
        }

        [HttpPost]
        public IActionResult Delete(UserDatum dlt)
        {
            db.Remove(dlt);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int Id)
        {
            var row = db.UserData.Find(Id);
            return View(row);
        }
        public IActionResult Privacy()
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
