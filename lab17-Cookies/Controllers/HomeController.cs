using Microsoft.AspNetCore.Mvc;

namespace lab17_Cache.Controllers
{
    public class HomeController : Controller
    {
        // Display the page
        public IActionResult Index()
        {
            return View();
        }

        // Store Cookie
        public IActionResult Store(string userName)
        {
            Response.Cookies.Append("UserName", userName);

            ViewBag.Message = "Cookie stored successfully!";
            return View("Index");
        }

        // Retrieve Cookie
        public IActionResult Retrieve()
        {
            string? userName = Request.Cookies["UserName"];

            if (userName != null)
                ViewBag.UserName = userName;
            else
                ViewBag.UserName = "Cookie not found!";

            return View("Index");
        }

        // Delete Cookie
        public IActionResult Delete()
        {
            Response.Cookies.Delete("UserName");

            ViewBag.Message = "Cookie deleted successfully!";
            return View("Index");
        }
    }
}