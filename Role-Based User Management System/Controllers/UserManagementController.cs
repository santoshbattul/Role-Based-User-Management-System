using Microsoft.AspNetCore.Mvc;

namespace Role_Based_User_Management_System.Controllers
{
    public class UserManagementController : Controller
    {
        public IActionResult NewUser()
        {
            return View();
        }
        public IActionResult Admin()
        {
            return View();
        }
    }
}
