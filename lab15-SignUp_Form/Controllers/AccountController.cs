using Microsoft.AspNetCore.Mvc;
using lab15_SignUp_Form.Models;

namespace lab15_SignUp_Form.Controllers
{
    public class AccountController : Controller
    {
        // Display Sign Up form
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }

        // Receive submitted form
        [HttpPost]
        public IActionResult Signup(User user)
        {
            if (ModelState.IsValid)
            {
                return View("Result", user);
            }

            return View(user);
        }
    }
}