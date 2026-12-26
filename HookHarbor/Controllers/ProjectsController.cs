using System.Security.Claims;
using HookHarbor.Models;
using HookHarbor.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HookHarbor.Controllers;

[Authorize(Policy = "ManageProjects")]

public class ProjectsController : Controller
{
    private readonly IProjectRepository _projects;

    public ProjectsController(IProjectRepository projects)
    {
        _projects = projects;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var list = await _projects.GetByUserAsync(UserId);
        return View(list);
    }


    [HttpGet] 
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Project project)
    {
        if (!ModelState.IsValid)
        {
            return View(project);
        }

        project.UserId = UserId;
        await _projects.CreateAsync(project);
        return RedirectToAction("Index");
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        Project? p=await _projects.GetByIdAsync(id, UserId);
        if (p != null)
        {
            return View(p);
        }
        else
        {
            return NotFound();
        }

    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([Bind("Id,Name")] Project project)
    {
        if (!ModelState.IsValid)
        {
            return View(project);
        }
        project.UserId = UserId;
        var update=await _projects.UpdateAsync(project);
        if (!update) return NotFound();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _projects.DeleteAsync(id, UserId);
        return RedirectToAction("Index");
    }
}