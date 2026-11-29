using HookHarbor.Models;

namespace HookHarbor.Repositories;

public interface IWebEndpointRepository : IRepository<WebEndpoint>
{
    Task<IEnumerable<WebEndpoint>> GetByProjectAsync(int projectId, string userId);
    Task<WebEndpoint?> GetByIdAsync(int id, string userId);
   
    Task<bool> UpdateAsync(WebEndpoint endpoint, string userId);
    Task<bool> SetEnabledAsync(int id, bool isEnabled, string userId);
    Task<bool> DeleteAsync(int id, string userId);

    Task<IEnumerable<WebEndpoint>> GetEnabledByProjectAsync(int projectId);
}