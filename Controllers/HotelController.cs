using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;
using System.Linq;

namespace TravelTourismManagementSystem.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(_context.Hotels.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                _context.Hotels.Add(hotel);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(hotel);
        }

        public IActionResult Edit(int id)
        {
            var hotel = _context.Hotels.Find(id);

            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        [HttpPost]
        public IActionResult Edit(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                _context.Hotels.Update(hotel);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(hotel);
        }

        public IActionResult Delete(int id)
        {
            var hotel = _context.Hotels.Find(id);

            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}