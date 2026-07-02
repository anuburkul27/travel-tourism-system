using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;

namespace TravelTourismManagementSystem.Controllers
{
    public partial class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }

            base.OnActionExecuting(context);
        }

        // ===========================
        // BOOKING LIST
        // ===========================
        public IActionResult Index()
        {
            var bookings = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .OrderByDescending(b => b.BookingId)
                .ToList();

            return View(bookings);
        }

        // ===========================
        // CREATE PAGE
        // ===========================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Packages = new SelectList(
                _context.Packages,
                "PackageId",
                "PackageName");

            ViewBag.Hotels = new SelectList(
                _context.Hotels,
                "HotelId",
                "HotelName");

            return View();
        }

        // ===========================
        // SAVE BOOKING
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Packages = new SelectList(
                    _context.Packages,
                    "PackageId",
                    "PackageName",
                    booking.PackageId);

                ViewBag.Hotels = new SelectList(
                    _context.Hotels,
                    "HotelId",
                    "HotelName",
                    booking.HotelId);

                return View(booking);
            }

            var hotel = _context.Hotels
                .FirstOrDefault(h => h.HotelId == booking.HotelId);

            if (hotel == null)
            {
                ModelState.AddModelError("", "Please select a hotel.");

                ViewBag.Packages = new SelectList(
                    _context.Packages,
                    "PackageId",
                    "PackageName",
                    booking.PackageId);

                ViewBag.Hotels = new SelectList(
                    _context.Hotels,
                    "HotelId",
                    "HotelName",
                    booking.HotelId);

                return View(booking);
            }

            booking.TotalAmount = hotel.Price * booking.Persons;

            booking.Status = "Pending";

            _context.Bookings.Add(booking);

            _context.SaveChanges();

            TempData["Success"] = "Booking created successfully.";

            return RedirectToAction("Confirmation", new
            {
                id = booking.BookingId
            });
        }
                    // ===========================
                    // BOOKING CONFIRMATION
                    // ===========================
        public IActionResult Confirmation(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // ===========================
        // EDIT (GET)
        // ===========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var booking = _context.Bookings.Find(id);

            if (booking == null)
            {
                return NotFound();
            }

            ViewBag.Packages = new SelectList(
                _context.Packages,
                "PackageId",
                "PackageName",
                booking.PackageId);

            ViewBag.Hotels = new SelectList(
                _context.Hotels,
                "HotelId",
                "HotelName",
                booking.HotelId);

            return View(booking);
        }

        // ===========================
        // EDIT (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Packages = new SelectList(
                    _context.Packages,
                    "PackageId",
                    "PackageName",
                    booking.PackageId);

                ViewBag.Hotels = new SelectList(
                    _context.Hotels,
                    "HotelId",
                    "HotelName",
                    booking.HotelId);

                return View(booking);
            }

            var hotel = _context.Hotels
                .FirstOrDefault(h => h.HotelId == booking.HotelId);

            if (hotel != null)
            {
                booking.TotalAmount = hotel.Price * booking.Persons;
            }

            _context.Bookings.Update(booking);
            _context.SaveChanges();

            TempData["Success"] = "Booking updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // DELETE
        // ===========================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var booking = _context.Bookings
                .FirstOrDefault(b => b.BookingId == id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();

                TempData["Success"] = "Booking deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // UPDATE PAYMENT STATUS
        // ===========================
        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var booking = _context.Bookings
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                return RedirectToAction(nameof(Index));
            }

            booking.Status = booking.Status == "Pending"
                ? "Completed"
                : "Pending";

            _context.Bookings.Update(booking);
            _context.SaveChanges();

            TempData["Success"] = "Payment status updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    
            // ===========================
        // GET HOTELS BY PACKAGE
        // ===========================
        [HttpGet]
        public JsonResult GetHotels(int id)
        {
            var package = _context.Packages
                .FirstOrDefault(p => p.PackageId == id);

            if (package == null)
            {
                return Json(new List<object>());
            }

            var hotels = _context.Hotels
                .Where(h => h.City == package.Location)
                .OrderBy(h => h.HotelName)
                .Select(h => new
                {
                    hotelId = h.HotelId,
                    hotelName = h.HotelName
                })
                .ToList();

            return Json(hotels);
        }

        // ===========================
        // GET HOTEL DETAILS
        // ===========================
        [HttpGet]
        public JsonResult GetHotelDetails(int id)
        {
            var hotel = _context.Hotels
                .Where(h => h.HotelId == id)
                .Select(h => new
                {
                    hotelId = h.HotelId,
                    hotelName = h.HotelName,
                    price = h.Price,
                    rating = h.Rating,
                    imagePath = h.ImagePath
                })
                .FirstOrDefault();

            if (hotel == null)
            {
                return Json(null);
            }

            return Json(hotel);
        }

        // ===========================
        // GET PACKAGE PRICE
        // ===========================
        [HttpGet]
        public JsonResult GetPackagePrice(int id)
        {
            var package = _context.Packages
                .Where(p => p.PackageId == id)
                .Select(p => new
                {
                    price = p.Price
                })
                .FirstOrDefault();

            return Json(package);
        }
    }
}