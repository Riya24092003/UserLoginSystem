using Microsoft.AspNetCore.Mvc;

namespace UserLoginSystem.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            string? username =
                HttpContext.Session.GetString("Username");

            if (username == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            ViewBag.Username = username;

            return View();
        }
    }
}