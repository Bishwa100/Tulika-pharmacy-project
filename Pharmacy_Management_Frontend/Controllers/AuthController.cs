using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models.DTO;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

public class AuthController : Controller
{
    private readonly HttpClient _httpClient;

    public AuthController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7225/api/");
    }

    [HttpGet]
    public IActionResult LoginAndSignup() => View();

    [HttpPost]
    public async Task<IActionResult> LoginAndSignup(string loginEmail, string loginPass)
    {
        // FIX: Trim spaces from email
        string cleanEmail = loginEmail?.Trim();

        var loginDto = new { Email = cleanEmail, Password = loginPass };

        var response = await _httpClient.PostAsJsonAsync("Auth/Login", loginDto);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
            if (result != null)
            {
                HttpContext.Session.SetString("JWT", result.JwtToken);
                HttpContext.Session.SetString("UserId", result.UserId.ToString());
                HttpContext.Session.SetString("Role", result.Role);

                string role = result.Role.ToLower();
                if (role.Contains("admin")) return RedirectToAction("Admin", "Home");
                if (role.Contains("pharmacist")) return RedirectToAction("PharmacistDashboard", "Home");

                return RedirectToAction("Index", "Home");
            }
        }

        TempData["Error"] = "Invalid email or password";
        return RedirectToAction("LoginAndSignup");
    }

    [HttpPost]
    public async Task<IActionResult> Signup(string signupName, string signupEmail, string signupPass, string signupPhone, string signupAddress)
    {
        // 1. FIX: Trim email
        string cleanEmail = signupEmail?.Trim();

        // 2. SERVER-SIDE PASSWORD VALIDATION (Security Best Practice)
        var hasSpecialChar = new Regex(@"[!@#$%^&*(),.?_"":{}|<>]");
        if (string.IsNullOrEmpty(signupPass) || signupPass.Length < 8 || !hasSpecialChar.IsMatch(signupPass))
        {
            TempData["Error"] = "Password must be at least 8 characters and contain a special character.";
            return RedirectToAction("LoginAndSignup");
        }

        var registerDto = new
        {
            Name = signupName,
            Email = cleanEmail,
            Password = signupPass,
            Phone = signupPhone,
            Address = signupAddress,
            Role = "Customer"
        };

        var response = await _httpClient.PostAsJsonAsync("Auth/Register", registerDto);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Account created! Please login.";
            return RedirectToAction("LoginAndSignup");
        }

        var errorMsg = await response.Content.ReadAsStringAsync();
        TempData["Error"] = $"Signup failed: {errorMsg}";
        return RedirectToAction("LoginAndSignup");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("LoginAndSignup");
    }
}