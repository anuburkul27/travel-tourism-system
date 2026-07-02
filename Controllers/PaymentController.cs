using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;

namespace TravelTourismManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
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

        // Payment Page
        public IActionResult Index(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        [HttpPost]
        public IActionResult Pay(int bookingId, string paymentMethod)
        {
            var booking = _context.Bookings
                .FirstOrDefault(x => x.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            Payment payment = new Payment
            {
                BookingId = booking.BookingId,
                PaymentMethod = paymentMethod,
                TransactionId = Guid.NewGuid().ToString().Substring(0, 10).ToUpper(),
                Amount = booking.TotalAmount,
                PaymentDate = DateTime.Now,
                Status = "Paid"
            };

            _context.Payments.Add(payment);

            // Booking Status Update
            booking.Status = "Paid";

            _context.SaveChanges();

            return RedirectToAction("Success", new { id = booking.BookingId });
        }

        public IActionResult Success(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Hotel)
                .FirstOrDefault(x => x.BookingId == id);

            return View(booking);
        }
    }
}