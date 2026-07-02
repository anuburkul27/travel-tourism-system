using Microsoft.AspNetCore.Mvc;

namespace TravelTourismManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.User = HttpContext.Session.GetString("UserName");

            return View();
        }
    }
}