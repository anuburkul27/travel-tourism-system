using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using System.Linq;

namespace TravelTourismManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            ViewBag.Users = _context.Users.Count();
            ViewBag.Packages = _context.Packages.Count();
            ViewBag.Bookings = _context.Bookings.Count();
            ViewBag.Payments = _context.Payments.Count();
            ViewBag.Hotels = _context.Hotels.Count();

            return View();
        }
    }
}