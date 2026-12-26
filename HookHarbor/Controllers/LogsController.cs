using System.Security.Claims;
using System.Text.Json;
using HookHarbor.Models;
using HookHarbor.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.Controllers
{
    [Authorize(Policy = "ManageProjects")]

    public class LogsController : Controller
    {
        private readonly IDeliveryRepository _deliveryRepo;

        public LogsController(IDeliveryRepository deliveryRepo)
        {
            _deliveryRepo = deliveryRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] DeliveryLogFilter filter)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            // Clamp pagination values server-side
            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = 10;

            var result = await _deliveryRepo.GetLogsAsync(userId, filter);

            // If user navigated past the last page (e.g. after filtering), clamp to last page
            if (result.TotalPages > 0 && filter.Page > result.TotalPages)
            {
                filter.Page = result.TotalPages;
                result = await _deliveryRepo.GetLogsAsync(userId, filter);
            }

            ViewBag.Filter = filter;
            ViewBag.Endpoints = await _deliveryRepo.GetUserEndpointsAsync(userId);

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var details = await _deliveryRepo.GetDetailsAsync(userId, id);
            if (details == null)
            {
                // Return 404 (not 403 Forbid) so we don't leak whether this DeliveryId exists
                return NotFound();
            }

            details.Payload = PrettyPrintJson(details.Payload);
            details.Attempts = await _deliveryRepo.GetAttemptsAsync(id);

            return View(details);
        }

        private static string PrettyPrintJson(string raw)
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
            catch
            {
                // Fallback to raw text if payload isn't valid JSON
                return raw;
            }
        }
    }
}
