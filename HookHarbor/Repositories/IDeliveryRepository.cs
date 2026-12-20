using HookHarbor.Models;

namespace HookHarbor.Repositories
{
    public interface IDeliveryRepository
    {
        Task<IEnumerable<DueDeliveryDto>> GetDueDeliveriesAsync(int limit = 10);
        Task RecordAttemptAsync(DeliveryAttempt attempt, string newStatus, int newAttemptCount, DateTime? nextRetryAt);

        Task<IEnumerable<FailedDeliveryDto>> GetFailedByUserAsync(string userId);
        Task<bool> ReplayFailedAsync(int deliveryId, string userId);
        Task<PagedResult<DeliveryLogRow>> GetLogsAsync(string userId, DeliveryLogFilter filter);
        Task<DeliveryLogDetails?> GetDetailsAsync(string userId, int deliveryId);
        Task<List<DeliveryAttempt>> GetAttemptsAsync(int deliveryId);
        Task<List<EndpointOptionDto>> GetUserEndpointsAsync(string userId);


    }
}
