using HookHarbor.Models;

namespace HookHarbor.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardViewModel> GetDashboardAsync(string userId);
    }
}
