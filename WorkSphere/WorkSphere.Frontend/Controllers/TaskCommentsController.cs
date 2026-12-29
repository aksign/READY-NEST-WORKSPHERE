using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using WorkSphere.Frontend.Models;

namespace WorkSphere.Frontend.Controllers
{
    public class TaskCommentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TaskCommentsController(IHttpClientFactory httpClientFactory)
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

            var comments = await client.GetFromJsonAsync<List<TaskCommentViewModel>>(
                "api/TaskComments");

            return View(comments ?? new List<TaskCommentViewModel>());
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

            var tasks = await client.GetFromJsonAsync<List<TaskViewModel>>(
                "api/WorkTasks");

            var users = await client.GetFromJsonAsync<List<UserViewModel>>(
                "api/Users");

            ViewBag.Tasks = tasks ?? new List<TaskViewModel>();
            ViewBag.Users = users ?? new List<UserViewModel>();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskCommentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("WorkSphereAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsJsonAsync(
                "api/TaskComments",
                new
                {
                    model.TaskId,
                    model.UserId,
                    model.CommentText
                });

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Unable to add comment.");

            return View(model);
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
                $"api/TaskComments/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            TempData["Error"] = "Unable to delete comment.";

            return RedirectToAction("Index");
        }
    }
}