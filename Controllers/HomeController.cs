using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Museum_Management_System.Models;
using System.Linq;
using Museum_Management_System.Data;

namespace Museum_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly MuseumContext _context;//new add

        public HomeController(MuseumContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var artworks = _context.Artworks
                .Where(a => a.ImagePath != null)
                .OrderByDescending(a => a.ArtworkId)
                .Take(3)
                .ToList();

            return View(artworks);

        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AdminDashboard()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "admin")
                return RedirectToAction("Login", "Auth");

            return View();
        }

        public IActionResult UserDashboard()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "user")
                return RedirectToAction("Login", "Auth");

            return View();
        }
    }
}
