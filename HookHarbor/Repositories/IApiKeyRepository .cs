using HookHarbor.Models;

namespace HookHarbor.Repositories
{
    public interface IApiKeyRepository : IRepository<ApiKey>
    {
        Task<IEnumerable<ApiKey>> GetByProjectAsync(int projectId, string userId);

        Task<bool> RevokeAsync(int id, string userId);

        Task<ApiKey?> GetByHashAsync(string hash);
    }
}