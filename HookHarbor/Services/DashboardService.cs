using HookHarbor.Models;
using HookHarbor.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace HookHarbor.Services
{
    public class DashboardService
    {
        private readonly IMemoryCache _cache;
        private readonly IDashboardRepository _repo;

        public DashboardService(IMemoryCache cache, IDashboardRepository repo)
        {
            _cache = cache;
            _repo = repo;
        }

        public async Task<DashboardViewModel> GetAsync(string userId)
        {
            var result = await _cache.GetOrCreateAsync($"dashboard:{userId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return await _repo.GetDashboardAsync(userId);
            });

            return result ?? new DashboardViewModel();
        }

        public void Invalidate(string userId)
        {
            _cache.Remove($"dashboard:{userId}");
        }
    }
}
