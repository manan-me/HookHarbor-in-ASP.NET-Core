using System.Text;
using HookHarbor.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.Controllers
{
    [Authorize(Policy = "ManageProjects")]

    public class TestReceiverController : Controller
    {
        private readonly TestReceiverState _state;

        public TestReceiverController(TestReceiverState state)
        {
            _state = state;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_state);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetState(bool isOn, int delaySeconds, string? signingSecret)
        {
            _state.IsOn = isOn;
            _state.DelaySeconds = Math.Clamp(delaySeconds, 0, 30);
            _state.SigningSecret = string.IsNullOrWhiteSpace(signingSecret) ? null : signingSecret.Trim();
            return RedirectToAction(nameof(Index));
        }


        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [Route("test-receiver/hook")]
        [HttpPost]
        public async Task<IActionResult> Hook()
        {
            string body;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                body = await reader.ReadToEndAsync();
            }

            string signature = Request.Headers["X-HookHarbor-Signature"].FirstOrDefault() ?? "(none)";

            // Log BEFORE delay so timed-out requests still appear in Recent list
            _state.AddRequest(new ReceivedRequest
            {
                ReceivedAt = DateTime.UtcNow,
                Signature = signature,
                Body = body
            });

            int delay = _state.DelaySeconds;
            if (delay > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(delay), HttpContext.RequestAborted);
            }
            if (!string.IsNullOrEmpty(_state.SigningSecret))
            {
                var expected = SignatureHelper.Sign(_state.SigningSecret, body);
                if (!string.Equals(signature, expected, StringComparison.OrdinalIgnoreCase))
                {
                    return Unauthorized(new { message = "Invalid signature" });
                }
            }


            if (_state.IsOn)
            {
                return Ok();
            }

            return StatusCode(503);
        }
    }
}
