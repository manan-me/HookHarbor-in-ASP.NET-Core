using HookHarbor.Models;

namespace HookHarbor.Repositories
{
    public interface IEventRepository : IRepository<WebhookEvent>
    {
        Task<WebhookEvent?> GetByIdempotencyKeyAsync(int projectId, string key);
        Task<int> CreateWithDeliveriesAsync(WebhookEvent evt, List<int> endpointIds);
    }
}
