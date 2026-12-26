using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using HookHarbor.Areas.Admin.Models;
using HookHarbor.Models;       // ApplicationUser jis namespace mein hai
using HookHarbor.Repositories; // IProjectRepository jis namespace mein hai

namespace HookHarbor.Areas.Admin.Controllers
{
   
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]

    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProjectRepository _projectRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly IMemoryCache _cache;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            IProjectRepository projectRepository,
            IAdminRepository adminRepository,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _projectRepository = projectRepository;
            _adminRepository = adminRepository;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var summary = await _cache.GetOrCreateAsync("admin-summary", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return await _adminRepository.GetSummaryAsync();
            });

            return View(summary);
        }

        public async Task<IActionResult> Users()
        {
            var currentUserId = _userManager.GetUserId(User);
            var users = await _userManager.Users.ToListAsync();
            var model = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var isDisabled = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

                model.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? "N/A",
                    Roles = roles.Any() ? string.Join(", ", roles) : "None",
                    IsDisabled = isDisabled,
                    IsCurrentUser = user.Id == currentUserId
                });
            }

            return View(model);
        }

        public async Task<IActionResult> Projects()
        {
            var projects = await _projectRepository.GetAllWithOwnerAsync();
            return View(projects);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DisableUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (id == currentUserId)
            {
                TempData["Error"] = "You cannot disable your own account.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Success"] = $"{user.Email} has been disabled.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);

            TempData["Success"] = $"{user.Email} has been enabled.";
            return RedirectToAction(nameof(Users));
        }
    }
}
