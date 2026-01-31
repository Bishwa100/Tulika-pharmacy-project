using Microsoft.AspNetCore.Mvc;

namespace Pharmacy_Management_Frontend.Controllers
{
    public class SupportController : Controller
    {
        public IActionResult support()
        {
            return View();
        }
        public IActionResult ticket()
        {
            return View();
        }
    }
}
