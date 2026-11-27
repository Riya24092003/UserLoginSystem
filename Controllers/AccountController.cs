using Microsoft.AspNetCore.Mvc;
using UserLoginSystem.Data;
using UserLoginSystem.Models;

namespace UserLoginSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var existingUser = _context.Users
                .FirstOrDefault(x =>
                    x.Username == user.Username &&
                    x.Password == user.Password);

            if (existingUser != null)
            {
                HttpContext.Session.SetString(
                    "Username",
                    existingUser.Username);

                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}