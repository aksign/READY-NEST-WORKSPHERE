using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WorkSphere.Frontend.Models;

namespace WorkSphere.Frontend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var projects = await client.GetFromJsonAsync<List<JsonElement>>(
                "api/Projects");

            var tasks = await client.GetFromJsonAsync<List<JsonElement>>(
                "api/WorkTasks");

            var model = new DashboardViewModel
            {
                TotalProjects = projects?.Count ?? 0,
                TotalTasks = tasks?.Count ?? 0,

                InProgressTasks = tasks?.Count(t =>
                    t.GetProperty("status").GetString() == "In Progress") ?? 0,

                CompletedTasks = tasks?.Count(t =>
                    t.GetProperty("status").GetString() == "Completed") ?? 0
            };

            return View(model);
        }
    }
}