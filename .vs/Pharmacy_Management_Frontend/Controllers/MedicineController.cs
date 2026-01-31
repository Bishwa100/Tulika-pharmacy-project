using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Pharmacy_Management_Frontend.Controllers
{
    
    public class MedicineController : Controller
    {
        
        public IActionResult my_order()
        {
            return View();
        }
        public IActionResult medicine_update()
        {
            return View();
        }
       



    }
}
