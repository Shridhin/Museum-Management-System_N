using Microsoft.AspNetCore.Mvc;
using Museum_Management_System.Data;
using System.Linq;

namespace Museum_Management_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly MuseumContext _context;

        public AuthController(MuseumContext context)
        {
            _context = context;
        }



       public IActionResult Login()
        {
            return View();
        }
     
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            try
            {
                var person = _context.Persons
                    .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (person != null)
                {
                    string role = person.Role.Trim().ToLower();
                  //  string role = user.Role?.Trim().ToLower();

                    HttpContext.Session.SetString("Username", person.Username);
                    HttpContext.Session.SetString("Role", role);

                    if (role == "admin")
                    {
                        return RedirectToAction("AdminDashboard", "Home");
                    }
                    else 
                        return RedirectToAction("UserDashboard", "Home");

                }
                ViewBag.Error = "Invalid username or password";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
