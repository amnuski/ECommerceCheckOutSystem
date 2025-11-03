using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using EcommerceCheckOut.MVC.Models;

namespace EcommerceCheckOut.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("http://localhost:5070/");
            return client;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();

            var payload = new { email = model.Email, password = model.Password };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/Auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                // Read API error message
                string? errorMessage = null;
                try
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var errorObj = JsonSerializer.Deserialize<ApiError>(json);
                    if (errorObj != null && !string.IsNullOrEmpty(errorObj.Message))
                        errorMessage = errorObj.Message;
                }
                catch
                {
                    errorMessage = await response.Content.ReadAsStringAsync();
                }

                ModelState.AddModelError(string.Empty, errorMessage ?? "Login failed");
                return View(model);
            }

            // Successful login
            var result = await response.Content.ReadAsStringAsync();
            var loginResp = JsonSerializer.Deserialize<LoginResponse>(result);
            if (loginResp == null)
            {
                ModelState.AddModelError("", "Invalid response from API");
                return View(model);
            }

            // Store JWT + Role in session
            HttpContext.Session.SetString("JWToken", loginResp.Token);
            HttpContext.Session.SetString("Role", loginResp.Role);

            // Show token on page (debug)
            model.JwtToken = loginResp.Token;

            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        private class ApiError
        {
            public string? Message { get; set; }
        }

        private class LoginResponse
        {
            public string Token { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
}
