using System.Security.Claims;
using HookHarbor.Helpers;
using HookHarbor.Models;
using HookHarbor.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.Controllers
{
    [Authorize(Policy = "ManageProjects")]

    public class ApiKeysController : Controller
    {
        private readonly IApiKeyRepository _apiKeys;
        private readonly IProjectRepository _projects;

        public ApiKeysController(IApiKeyRepository apiKeys, IProjectRepository projects)
        {
            _apiKeys = apiKeys;
            _projects = projects;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Index(int projectId)
        {
            var project = await _projects.GetByIdAsync(projectId, UserId);
            if (project == null)
            {
                return NotFound();
            }

            ViewBag.ProjectId = project.Id;
            ViewBag.ProjectName = project.Name;

            HttpContext.Session.SetInt32("CurrentProjectId", project.Id);

            var keys = await _apiKeys.GetByProjectAsync(projectId, UserId);
            return View(keys);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int projectId)
        {
            var project = await _projects.GetByIdAsync(projectId, UserId);
            if (project == null)
            {
                return NotFound();
            }

            ViewBag.ProjectId = project.Id;
            ViewBag.ProjectName = project.Name;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int projectId, string name)
        {
            var project = await _projects.GetByIdAsync(projectId, UserId);
            if (project == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("name", "Key name is required.");
                ViewBag.ProjectId = project.Id;
                ViewBag.ProjectName = project.Name;
                return View();
            }

            string key = ApiKeyHelper.Generate();

            var apiKey = new ApiKey
            {
                ProjectId = projectId,
                Name = name.Trim(),
                KeyPrefix = key.Substring(0, 11),
                KeyHash = ApiKeyHelper.Hash(key)
            };

            await _apiKeys.CreateAsync(apiKey);

            ViewBag.ProjectId = project.Id;
            ViewBag.NewKey = key;

            return View("Created");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Revoke(int id, int projectId)
        {
            await _apiKeys.RevokeAsync(id, UserId);
            return RedirectToAction("Index", new { projectId });
        }
    }
}