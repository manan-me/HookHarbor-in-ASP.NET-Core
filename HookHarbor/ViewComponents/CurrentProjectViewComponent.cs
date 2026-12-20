using System.Security.Claims;
using HookHarbor.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.ViewComponents
{
    public class CurrentProjectViewComponent : ViewComponent
    {
        private readonly IProjectRepository _projectrepo;
        public CurrentProjectViewComponent(IProjectRepository projectrepo) { 
        _projectrepo = projectrepo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var projectId = HttpContext.Session.GetInt32("CurrentProjectId");

            if (projectId == null) { 
            
             return Content(string.Empty);
            }
            var UserId=UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(UserId))
            {
                return Content(string.Empty);
            }
            var project = await _projectrepo.GetByIdAsync(projectId.Value, UserId);
            if (project == null)
            {
                // Project was deleted or doesn't belong to user -> render nothing
                return Content(string.Empty);
            }

            // D. Send the project object to Default.cshtml
            return View(project);

        }
    }
}
