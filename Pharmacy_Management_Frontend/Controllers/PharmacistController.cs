using Microsoft.AspNetCore.Mvc;


public class PharmacistController : Controller
{
    

    [HttpPost]
    public IActionResult Create()
    {
        if (!ModelState.IsValid)
            return BadRequest();

       

        return Json(new { success = true });
    }

    
}