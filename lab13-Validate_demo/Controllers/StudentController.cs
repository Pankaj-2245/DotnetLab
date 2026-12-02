using Microsoft.AspNetCore.Mvc;
using Validatedemo.Models;
namespace ValidationDemo.Controllers
{
    public class StudentController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Student student)
        {
            if (ModelState.IsValid)
            {
                return View("Success", student);
            }

            return View(student);
        }
    }
}