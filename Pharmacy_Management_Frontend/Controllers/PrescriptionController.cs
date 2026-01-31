using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Frontend.Models.DTO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Pharmacy_Management_Frontend.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _backendBaseUrl = "https://localhost:7225/";

        public PrescriptionController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_backendBaseUrl);
        }

        /// <summary>
        /// Displays the Shopping Cart and Prescription Upload Form
        /// URL: /Prescription/carted_med
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> carted_med()
        {
            // Retrieve UserId from Session (set during Login)
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // 1. Fetch cart data from the Backend API
                var responseString = await _httpClient.GetStringAsync($"api/cart/{userId}");

                // 2. Deserialize with case-insensitivity to match JSON naming conventions
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<CartResponseDto>(responseString, options);

                // Pass the backend URL to the view for image rendering
                ViewBag.BackendUrl = _backendBaseUrl;

                // 3. Return the list of items to the View
                return View(data?.Items ?? new List<CartDto>());
            }
            catch (Exception ex)
            {
                // Log the error in a real application
                return View(new List<CartDto>());
            }
        }

        /// <summary>
        /// Displays the Processing/Timer page after prescription upload
        /// URL: /Prescription/timer
        /// </summary>
        public IActionResult timer()
        {
            return View();
        }

        public IActionResult validation()
        {
            // Explicitly returning the "validation" view file
            return View();
        }
        [HttpGet]
        public IActionResult ViewPrescription(Guid id)
        {
            // pass id to view
            ViewBag.PrescriptionId = id;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPrescriptions()
        {
            var token = HttpContext.Session.GetString("Token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("Prescription");

            if (!response.IsSuccessStatusCode)
                return Unauthorized();

            var data = await response.Content
                .ReadFromJsonAsync<List<PrescriptionDetailsDto>>();

            return Json(data);
        }
    }
}