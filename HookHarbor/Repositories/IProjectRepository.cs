using HookHarbor.Models;
using HookHarbor.Areas.Admin.Models;

namespace HookHarbor.Repositories
{
    public interface IProjectRepository : IRepository<Project>
    {
         Task<IEnumerable<Project>> GetByUserAsync(string userId);

         Task<Project?> GetByIdAsync(int id, string userId);


        new Task<bool> UpdateAsync(Project project);

        Task<bool> DeleteAsync(int id, string userId);


        Task<IEnumerable<AdminProjectViewModel>> GetAllWithOwnerAsync();



    }
}
