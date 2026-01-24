using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Frontend.Models.DTO;
using System.Net.Http.Headers;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7225/"); // 🔁 backend URL
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var medicines = await _httpClient.GetFromJsonAsync<List<MedicineViewDto>>(
            "api/Medicine"
        );
        ViewBag.BackendUrl = "https://localhost:7225/";
        return View(medicines);
    }
    [HttpGet]
    public async Task<IActionResult> Admin()
    {
        var token = HttpContext.Session.GetString("JWT");
        if (string.IsNullOrEmpty(token)) return RedirectToAction("LoginAndSignup", "Auth");

        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        try
        {
            // Call your backend API
            var response = await _httpClient.GetAsync("api/AdminDashboard/stats");

            if (response.IsSuccessStatusCode)
            {
                var stats = await response.Content.ReadFromJsonAsync<AdminDashboardDto>();
                return View(stats); // Pass the DYNAMIC data to the view
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API Error: {ex.Message}");
        }

        // Return empty model if API fails so the page doesn't crash
        return View(new AdminDashboardDto());
    }
    [HttpGet]
    public async Task<IActionResult> Pharmacist()
    {
        // This will look for Views/Home/PharmacistDashboard.cshtml
        return View();
    }
    [HttpGet]
    public IActionResult analytics()
    {
        // This will look for Views/Home/PharmacistDashboard.cshtml
        return View();
    }
    [HttpGet]
    //public IActionResult PharmacistDashboard()
    //{
    //    // This looks for Views/Home/pharmacist.cshtml
    //    return View();
    //}
    public IActionResult PharmacistDashboard()
    {
        // Optional: Security check to ensure user is actually a pharmacist
        

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(Pharmacy_Management_Frontend.Models.DTO.MedicineDto dto)
    {
        using var content = new MultipartFormDataContent();

        content.Add(new StringContent(dto.medicineName),"Name");
        content.Add(new StringContent(dto.Price.ToString()), "Price");
        content.Add(new StringContent(dto.StockQuantity.ToString()), "StockQuantity");

        if (dto.ImageFile != null)
        {
            var streamContent = new StreamContent(dto.ImageFile.OpenReadStream());
            streamContent.Headers.ContentType =
                new MediaTypeHeaderValue(dto.ImageFile.ContentType);

            content.Add(streamContent, "ImageFile", dto.ImageFile.FileName);
        }

        var response = await _httpClient.PostAsync("api/Medicines", content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Failed to add medicine";
            return View();
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> landing()
    {
        try
        {
            var medicines = await _httpClient.GetFromJsonAsync<List<MedicineViewDto>>("api/Medicine");
            // Ensure we pass a non-null list to prevent view errors
            return View(medicines ?? new List<MedicineViewDto>());
        }
        catch
        {
            return View(new List<MedicineViewDto>());
        }
    }
}
