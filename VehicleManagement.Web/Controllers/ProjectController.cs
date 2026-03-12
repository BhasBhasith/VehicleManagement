using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class ProjectController : Controller
{
    private readonly ProjectService _projectService;

    public ProjectController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetProjectListQuery { Page = page, PageSize = pageSize };
        var result = await _projectService.GetProjectListAsync(query, cancellationToken);
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateProjectViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProjectViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new CreateProjectCommand
            {
                ClientName = model.ClientName,
                ClientContactPerson = model.ClientContactPerson,
                ClientPhoneNumber = model.ClientPhoneNumber,
                ClientEmail = model.ClientEmail,
                ProjectName = model.ProjectName,
                SiteAddress = model.SiteAddress,
                GpsLocation = model.GpsLocation,
                AgreementDate = model.AgreementDate,
                ProjectEstimationFrom = model.ProjectEstimationFrom,
                ProjectEstimationTo = model.ProjectEstimationTo,
                ProjectEstimatedBudget = model.ProjectEstimatedBudget,
                ProjectDescription = model.ProjectDescription,
                ProjectManagerName = model.ProjectManagerName,
                ProjectManagerContact = model.ProjectManagerContact,
                ProjectTeamMembers = model.ProjectTeamMembers,
                BillingCycle = model.BillingCycle,
                ProjectStatus = model.ProjectStatus
            };
            await _projectService.CreateProject(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var project = await _projectService.GetProjectById(id, cancellationToken);
        if (project == null)
            return NotFound();

        var model = new EditProjectViewModel
        {
            ProjectId = project.ProjectId,
            ClientName = project.ClientName,
            ClientContactPerson = project.ClientContactPerson,
            ClientPhoneNumber = project.ClientPhoneNumber,
            ClientEmail = project.ClientEmail,
            ProjectName = project.ProjectName,
            SiteAddress = project.SiteAddress,
            GpsLocation = project.GpsLocation,
            AgreementDate = project.AgreementDate,
            ProjectEstimationFrom = project.ProjectEstimationFrom,
            ProjectEstimationTo = project.ProjectEstimationTo,
            ProjectEstimatedBudget = project.ProjectEstimatedBudget,
            ProjectDescription = project.ProjectDescription,
            ProjectManagerName = project.ProjectManagerName,
            ProjectManagerContact = project.ProjectManagerContact,
            ProjectTeamMembers = project.ProjectTeamMembers,
            BillingCycle = project.BillingCycle,
            ProjectStatus = project.ProjectStatus
        };
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProjectViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new UpdateProjectCommand
            {
                ProjectId = model.ProjectId,
                ClientName = model.ClientName,
                ClientContactPerson = model.ClientContactPerson,
                ClientPhoneNumber = model.ClientPhoneNumber,
                ClientEmail = model.ClientEmail,
                ProjectName = model.ProjectName,
                SiteAddress = model.SiteAddress,
                GpsLocation = model.GpsLocation,
                AgreementDate = model.AgreementDate,
                ProjectEstimationFrom = model.ProjectEstimationFrom,
                ProjectEstimationTo = model.ProjectEstimationTo,
                ProjectEstimatedBudget = model.ProjectEstimatedBudget,
                ProjectDescription = model.ProjectDescription,
                ProjectManagerName = model.ProjectManagerName,
                ProjectManagerContact = model.ProjectManagerContact,
                ProjectTeamMembers = model.ProjectTeamMembers,
                BillingCycle = model.BillingCycle,
                ProjectStatus = model.ProjectStatus
            };
            await _projectService.UpdateProject(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _projectService.DeleteProject(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
