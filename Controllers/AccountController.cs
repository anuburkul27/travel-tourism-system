using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TravelTourismManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= REGISTER =================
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
                // Email already exists?
                var exists = _context.Users.Any(x => x.Email == user.Email);

                if (exists)
                {
                    ViewBag.Error = "Email already registered.";
                    return View(user);
                }

                user.Role = "User";

                _context.Users.Add(user);
                _context.SaveChanges();

                TempData["Success"] = "Registration Successful. Please Login.";

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password";
                return View();
            }

            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Dashboard");
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}