using Microsoft.AspNetCore.Mvc;

namespace lab18_Session.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Store data in Session
        [HttpPost]
        public IActionResult Store(string name)
        {
            HttpContext.Session.SetString("UserName", name);

            ViewBag.Message = "Data stored successfully!";
            return View("Index");
        }

        // Retrieve data from Session
        public IActionResult Retrieve()
        {
            string? name = HttpContext.Session.GetString("UserName");

            ViewBag.Name = name;

            return View();
        }

        // Remove session data
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("UserName");

            ViewBag.Message = "Session data cleared!";
            return View("Index");
        }
    }
}