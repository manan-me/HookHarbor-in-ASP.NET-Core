using System.Diagnostics;
using System.Text;
using HookHarbor.Models;
using HookHarbor.Repositories;
using HookHarbor.Hubs;
using Microsoft.AspNetCore.SignalR;


namespace HookHarbor.Services
{
    public class DeliveryWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHubContext<DeliveryHub> _hub;
        private readonly ILogger<DeliveryWorker> _logger;

        public DeliveryWorker(
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            IHubContext<DeliveryHub> hub,
            ILogger<DeliveryWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _hub = hub;
            _logger = logger;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var deliveryRepo = scope.ServiceProvider.GetRequiredService<IDeliveryRepository>();

                    var dueDeliveries = await deliveryRepo.GetDueDeliveriesAsync(10);

                    foreach (var item in dueDeliveries)
                    {
                        if (stoppingToken.IsCancellationRequested)
                            break;

                        try
                        {
                            await ProcessDeliveryAsync(item, deliveryRepo, stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error processing DeliveryId {DeliveryId}", item.DeliveryId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in DeliveryWorker loop");
                }

                try
                {
                    await Task.Delay(2000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task ProcessDeliveryAsync(
            DueDeliveryDto item,
            IDeliveryRepository deliveryRepo,
            CancellationToken stoppingToken)
        {
            var client = _httpClientFactory.CreateClient();
            var signature = SignatureHelper.Sign(item.SigningSecret, item.Payload);

            using var request = new HttpRequestMessage(HttpMethod.Post, item.Url);
            request.Content = new StringContent(item.Payload, Encoding.UTF8, "application/json");
            request.Headers.Add("X-HookHarbor-Signature", signature);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

            var stopwatch = Stopwatch.StartNew();
            int? statusCode = null;
            string? responseBody = null;
            string? errorMessage = null;
            bool isSuccess = false;

            try
            {
                using var response = await client.SendAsync(request, timeoutCts.Token);
                stopwatch.Stop();

                statusCode = (int)response.StatusCode;
                var rawBody = await response.Content.ReadAsStringAsync(stoppingToken);
                responseBody = rawBody.Length > 2000 ? rawBody.Substring(0, 2000) : rawBody;
                isSuccess = response.IsSuccessStatusCode; // 200-299
            }
            catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
            {
                stopwatch.Stop();
                statusCode = null;
                errorMessage = "Timeout";
            }
            catch (HttpRequestException ex)
            {
                stopwatch.Stop();
                statusCode = null;
                errorMessage = ex.Message.Length > 500 ? ex.Message.Substring(0, 500) : ex.Message;
            }

            var attempt = new DeliveryAttempt
            {
                DeliveryId = item.DeliveryId,
                StatusCode = statusCode,
                ResponseBody = responseBody,
                LatencyMs = (int)stopwatch.ElapsedMilliseconds,
                ErrorMessage = errorMessage,
                AttemptedAt = DateTime.UtcNow
            };

            int newAttemptCount = item.AttemptCount + 1;
            string newStatus;
            DateTime? nextRetryAt;

            if (isSuccess)
            {
                newStatus = "Delivered";
                nextRetryAt = null;
            }
            else if (newAttemptCount >= RetryPolicy.MaxAttempts)
            {
                newStatus = "Failed";
                nextRetryAt = null;
            }
            else
            {
                newStatus = "Pending";
                nextRetryAt = DateTime.UtcNow.Add(RetryPolicy.GetDelay(newAttemptCount));
            }









            await deliveryRepo.RecordAttemptAsync(attempt, newStatus, newAttemptCount, nextRetryAt);

            try
            {
                await _hub.Clients.User(item.OwnerId).SendAsync("DeliveryUpdated", new
                {
                    deliveryId = item.DeliveryId,
                    status = newStatus,
                    attemptCount = newAttemptCount,
                    lastStatusCode = attempt.StatusCode,
                    latencyMs = attempt.LatencyMs
                }, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SignalR notification failed for DeliveryId {DeliveryId}", item.DeliveryId);
            }


        }
    }
}
