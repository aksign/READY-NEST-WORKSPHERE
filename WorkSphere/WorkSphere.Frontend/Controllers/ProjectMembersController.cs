using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using WorkSphere.Frontend.Models;

namespace WorkSphere.Frontend.Controllers
{
    public class ProjectMembersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProjectMembersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var members = await client.GetFromJsonAsync<List<ProjectMemberViewModel>>(
                "api/ProjectMembers");

            return View(members ?? new List<ProjectMemberViewModel>());
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var projects = await client.GetFromJsonAsync<List<ProjectViewModel>>(
                "api/Projects");

            var users = await client.GetFromJsonAsync<List<UserViewModel>>(
                "api/Users");

            ViewBag.Projects = projects ?? new List<ProjectViewModel>();
            ViewBag.Users = users ?? new List<UserViewModel>();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectMemberViewModel model)
        {
            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsJsonAsync(
                "api/ProjectMembers",
                new
                {
                    model.ProjectId,
                    model.UserId
                });

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            TempData["Error"] = "Unable to add project member.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync(
                $"api/ProjectMembers/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            TempData["Error"] = "Unable to remove project member.";

            return RedirectToAction("Index");
        }
    }
}