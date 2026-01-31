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
    [HttpPost]
    public async Task<IActionResult> ResetPassword(string email, string newPassword)
    {
        var dto = new { Email = email.Trim(), NewPassword = newPassword };
        var response = await _httpClient.PostAsJsonAsync("Auth/ResetPassword", dto);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Password reset! You can now login.";
        }
        else
        {
            TempData["Error"] = "Failed to reset password. Check your email.";
        }
        return RedirectToAction("LoginAndSignup");
    }
    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("LoginAndSignup");
    }
    [HttpPost]
    public async Task<IActionResult> ResetPassword([FromBody] System.Text.Json.JsonElement model)
    {
        try
        {
            // 1. Extract values from the JSON sent by the browser
            var email = model.GetProperty("email").GetString();
            var password = model.GetProperty("password").GetString();

            // 2. Prepare the payload for the Backend API
            // Note: The Backend is looking for "email" and "password" (lowercase) 
            // because of how JsonElement.GetProperty works there.
            var payload = new { email = email.Trim(), password = password };

            // 3. Call the Backend API
            var response = await _httpClient.PostAsJsonAsync("Auth/ResetPassword", payload);

            if (response.IsSuccessStatusCode)
            {
                return Ok(new { message = "Success" });
            }

            // If backend returns 404/400, catch the message
            var errorContent = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            var msg = errorContent.TryGetProperty("message", out var m) ? m.GetString() : "Update failed";

            return BadRequest(new { message = msg });
        }
        catch (Exception ex)
        {
            // This ensures if it fails, it returns JSON, not a "Microsoft..." text crash
            return StatusCode(500, new { message = "Internal Error: " + ex.Message });
        }
    }
}