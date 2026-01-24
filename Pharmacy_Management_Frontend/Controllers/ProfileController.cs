using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Pharmacy_Management_Frontend.Controllers
{
    public class ProfileController : Controller
    {
        private readonly HttpClient _httpClient;

        // ONLY ONE constructor to avoid the "Multiple constructors" error
        public ProfileController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            // Ensure this port matches your Backend API port
            _httpClient.BaseAddress = new Uri("https://localhost:7225/api/");
        }

        // Explicit HttpGet to avoid "AmbiguousMatchException"
        [HttpGet]
        public async Task<IActionResult> profile()
        {
            // 1. Retrieve the JWT from the session
            var token = HttpContext.Session.GetString("JWT");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("LoginAndSignup", "Auth");
            }

            try
            {
                // 2. Attach the Bearer token
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // 3. Call the Backend API (UserController -> GetProfile)
                var response = await _httpClient.GetAsync("User/Profile");

                if (response.IsSuccessStatusCode)
                {
                    var userData = await response.Content.ReadFromJsonAsync<dynamic>();
                    return View(userData);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("LoginAndSignup", "Auth");
                }
            }
            catch (Exception ex)
            {
                // Log error or show a friendly message
                ViewBag.Error = "Could not connect to the server.";
            }

            return View();
        }
    }
}