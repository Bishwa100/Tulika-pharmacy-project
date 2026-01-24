using Microsoft.AspNetCore.Mvc;

namespace Pharmacy_Management_Frontend.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult payment()
        {
            return View();
        }
        public IActionResult admin_payment()
        {
            return View();
        }
        public IActionResult PaymentSucess()
        {
            return View();
        }
    }
}
