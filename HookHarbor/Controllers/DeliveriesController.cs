using System.Security.Claims;
using HookHarbor.Repositories;
using HookHarbor.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.Controllers
{
    [Authorize(Policy = "ManageProjects")]

    public class DeliveriesController : Controller
    {
        private readonly IDeliveryRepository _deliveryRepo;
        private readonly DashboardService _dashboardService;

        public DeliveriesController(
            IDeliveryRepository deliveryRepo,
            DashboardService dashboardService)
        {
            _deliveryRepo = deliveryRepo;
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> Failed()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var failed = await _deliveryRepo.GetFailedByUserAsync(userId);
            return View(failed);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Replay(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false });
            }

            bool replayed = await _deliveryRepo.ReplayFailedAsync(id, userId);
            if (replayed)
            {
                _dashboardService.Invalidate(userId);
            }

            return Json(new { success = replayed });
        }
    }
}
