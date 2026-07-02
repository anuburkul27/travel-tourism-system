using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;
using System.Linq;

namespace TravelTourismManagementSystem.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Reviews.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Review review)
        {
            if (ModelState.IsValid)
            {
                _context.Reviews.Add(review);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(review);
        }
    }
}