using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Role_Based_User_Management_System.Models;

namespace Role_Based_User_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        { 
            return View();
        }
       

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult RedirectToRole(string role)
        {
            if (role == "Admin")
            {
                return RedirectToAction("Admin", "UserManagement");
            }
            else if (role == "NewUser")
            {
                return RedirectToAction("NewUser", "UserManagement");
            }

            return RedirectToAction("NewUser");
        }
    }
}
