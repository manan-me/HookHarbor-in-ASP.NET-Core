using HookHarbor.Areas.Admin.Models;

namespace HookHarbor.Repositories
{
    public interface IAdminRepository
    {
        Task<AdminSummaryViewModel> GetSummaryAsync();
    }
}