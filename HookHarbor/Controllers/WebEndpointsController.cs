using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HookHarbor.Repositories;
using System.Security.Claims;
using HookHarbor.Models;
using System.Security.Cryptography;

namespace HookHarbor.Controllers
{

    [Authorize(Policy = "ManageProjects")]

    public class EndpointsController : Controller
    {
        private readonly IProjectRepository _projects;
        private readonly IWebEndpointRepository _endpoints;


        public EndpointsController(IProjectRepository projects, IWebEndpointRepository endpoints)
        {
            _projects = projects;
            _endpoints = endpoints;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;


        public async Task<IActionResult> Index(int projectId)
        {
            var project=await _projects.GetByIdAsync(projectId,UserId);
            if (project == null) { 
                 return NotFound();
            }
            ViewBag.ProjectId = project.Id;
            ViewBag.ProjectName = project.Name;
            HttpContext.Session.SetInt32("CurrentProjectId", project.Id);
            return View(await  _endpoints.GetByProjectAsync(project.Id,UserId));
        }


        [HttpGet]
        public async Task<IActionResult> Create(int projectId)
        {
            var project = await _projects.GetByIdAsync(projectId, UserId);
            if (project == null)
            {
                return NotFound();
            }
            ViewBag.ProjectId = project.Id;
            ViewBag.ProjectName = project.Name;
            return View(new WebEndpoint { ProjectId =project.Id});

        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProjectId,Url,EventTypes")] WebEndpoint endpoint)
        {
            var project = await _projects.GetByIdAsync(endpoint.ProjectId, UserId);
            if (project == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.ProjectId = project.Id;
                ViewBag.ProjectName = project.Name;
                return View(endpoint);
            }
            endpoint.SigningSecret = "whsec_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLower();

            await _endpoints.CreateAsync(endpoint);

            return RedirectToAction("Index", new { projectId = endpoint.ProjectId });


        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var endpoint= await _endpoints.GetByIdAsync(id, UserId);
            if(endpoint == null)
            {
                return NotFound();
            }
            return View(endpoint);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Url,EventTypes")] WebEndpoint endpoint)
        {
            var exists = await _endpoints.GetByIdAsync(endpoint.Id, UserId);
            if(exists == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                endpoint.ProjectId = exists.ProjectId;
                endpoint.SigningSecret = exists.SigningSecret;
                return View(endpoint);
            }

            await _endpoints.UpdateAsync(endpoint,UserId);
            return RedirectToAction("Index", new { projectId=exists.ProjectId});


        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int projectId)
        {
            await _endpoints.DeleteAsync(id, UserId);
            return RedirectToAction("Index", new { projectId });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id, bool isEnabled)
        {
            var ok = await _endpoints.SetEnabledAsync(id, isEnabled, UserId);
            if (!ok) return NotFound();
            return Ok();
        }

    }
}
