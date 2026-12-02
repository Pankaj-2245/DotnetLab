using Microsoft.AspNetCore.Mvc;
using SimpleInterest.Models;

namespace SimpleInterest.Controllers
{
    public class InterestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Interest si)
        {
            si.SimInterest = (si.Principal * si.Rate * si.Time) / 100;

            return View("Result", si);
        }
    }
}