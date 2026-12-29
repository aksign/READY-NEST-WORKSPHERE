using Microsoft.AspNetCore.Mvc;
using WorkSphere.Frontend.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace WorkSphere.Frontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            var response = await client.PostAsJsonAsync(
                "api/Auth/Login",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();

            if (!result.TryGetProperty("token", out var token))
            {
                ModelState.AddModelError("", "Login response is invalid.");
                return View(model);
            }

            
            HttpContext.Session.SetString("JWToken", token.GetString()!);

            HttpContext.Session.SetString(
                "UserRole",
                result.GetProperty("user")
                      .GetProperty("role")
                      .GetString()!
            );

            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }
    }
}