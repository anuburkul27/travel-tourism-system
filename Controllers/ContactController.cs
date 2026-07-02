using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;

namespace TravelTourismManagementSystem.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _context.Contacts.Add(contact);
                _context.SaveChanges();

                ViewBag.Message = "Message Sent Successfully!";
            }

            return View();
        }
    }
}