using System.Text.Json;
using HookHarbor.Helpers;
using HookHarbor.Models;
using HookHarbor.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HookHarbor.Controllers
{
    [Route("api/events")]
    public class ApiEventsController : ControllerBase
    {
        private readonly IApiKeyRepository _apiKeys;
        private readonly IEventRepository _events;
        private readonly IWebEndpointRepository _endpoints;

        public ApiEventsController(IApiKeyRepository apiKeys, IEventRepository events,
                                   IWebEndpointRepository endpoints)
        {
            _apiKeys = apiKeys;
            _events = events;
            _endpoints = endpoints;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EventRequest? request)
        {



            // 1. API key -> 401
            string? key = Request.Headers["X-Api-Key"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(key))
                return Unauthorized(new { error = "Missing X-Api-Key header." });

            var apiKey = await _apiKeys.GetByHashAsync(ApiKeyHelper.Hash(key));
            if (apiKey == null)
                return Unauthorized(new { error = "Invalid or revoked API key." });

            // 2. validation -> 400
            string? idempotencyKey = Request.Headers["Idempotency-Key"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 100)
                return BadRequest(new { error = "Idempotency-Key header is required (max 100 characters)." });

            if (request == null || !ModelState.IsValid)
                return BadRequest(new { error = "Invalid request body. eventType and payload are required." });

            if (request.Payload.ValueKind == JsonValueKind.Undefined ||
                request.Payload.ValueKind == JsonValueKind.Null)
                return BadRequest(new { error = "payload is required." });

            string eventType = request.EventType.Trim();

            // 3. duplicate check -> 200 with the old event
            var existing = await _events.GetByIdempotencyKeyAsync(apiKey.ProjectId, idempotencyKey);
            if (existing != null)
                return Ok(new { eventId = existing.Id, duplicate = true });

            // 4. which enabled endpoints subscribe to this event type
            var endpoints = await _endpoints.GetEnabledByProjectAsync(apiKey.ProjectId);
            var endpointIds = endpoints
                .Where(e => e.EventTypes.Split(',')
                    .Select(t => t.Trim())
                    .Contains(eventType, StringComparer.OrdinalIgnoreCase))
                .Select(e => e.Id)
                .ToList();

            var evt = new WebhookEvent
            {
                ProjectId = apiKey.ProjectId,
                EventType = eventType,
                Payload = request.Payload.GetRawText(),
                IdempotencyKey = idempotencyKey
            };

            // 5. save event + deliveries in one transaction -> 202
            try
            {
                int eventId = await _events.CreateWithDeliveriesAsync(evt, endpointIds);
                return Accepted(new { eventId, deliveries = endpointIds.Count });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // two identical requests arrived at the same moment; the unique index stopped the second
                var again = await _events.GetByIdempotencyKeyAsync(apiKey.ProjectId, idempotencyKey);
                return Ok(new { eventId = again?.Id, duplicate = true });
            }
        }
    }
}