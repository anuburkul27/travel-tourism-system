using Microsoft.AspNetCore.Mvc;
using TravelTourismManagementSystem.Data;
using TravelTourismManagementSystem.Models;
using System.Linq;

namespace TravelTourismManagementSystem.Controllers
{
    public class PackageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PackageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================
        // LIST (IMAGE LOGIC ADDED)
        // =====================
        public IActionResult Index()
        {
            // Login Check
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var packages = _context.Packages.ToList();

            foreach (var item in packages)
            {
                if (item.PackageName.Contains("Goa"))
                    item.ImagePath = "goa.jpg";

                else if (item.PackageName.Contains("Manali"))
                    item.ImagePath = "manali.jpg";

                else if (item.PackageName.Contains("Kashmir"))
                    item.ImagePath = "kashmir.jpg";

                else if (item.PackageName.Contains("Jaipur"))
                    item.ImagePath = "jaipur.jpg";

                else if (item.PackageName.Contains("Ooty"))
                    item.ImagePath = "ooty.jpg";

                else if (item.PackageName.Contains("Shimla"))
                    item.ImagePath = "shimla.jpg";

                else if (item.PackageName.Contains("Kerala"))
                    item.ImagePath = "kerala.jpg";

                else if (item.PackageName.Contains("Andaman"))
                    item.ImagePath = "andaman.jpg";

                else
                    item.ImagePath = "default.jpg";
            }

            return View(packages);
        }
        // Create Package
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Package package)
        {
            if (ModelState.IsValid)
            {
                _context.Packages.Add(package);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(package);
        }

        // Edit Package
        public IActionResult Edit(int id)
        {
            var package = _context.Packages.Find(id);

            if (package == null)
                return NotFound();

            return View(package);
        }

        [HttpPost]
        public IActionResult Edit(Package package)
        {
            if (ModelState.IsValid)
            {
                _context.Packages.Update(package);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(package);
        }

        // Delete Package
        public IActionResult Delete(int id)
        {
            var package = _context.Packages.Find(id);

            if (package != null)
            {
                _context.Packages.Remove(package);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // Package Details
        public IActionResult Details(int id)
        {
            var package = _context.Packages.Find(id);

            if (package == null)
                return NotFound();

            return View(package);
        }
    }
}
