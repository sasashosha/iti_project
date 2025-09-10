using Microsoft.AspNetCore.Mvc;
using Proj1.Models;

namespace Proj1.Controllers
{
    public class UserController : Controller
    {
        MyContext db = new MyContext();

        /*------------------------------------------------------------------*/

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("", "Email already exists");
                    return View(user);
                }

                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }
            return View(user);
        }

        /*------------------------------------------------------------------*/

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                // Store user information in session
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Fname);
                return RedirectToAction("Index", "Product");
            }
            ModelState.AddModelError("", "Invalid email or password");
            return View();
        }

        /*------------------------------------------------------------------*/

        public IActionResult Index()
        {
            return View();
        }
    }
}
