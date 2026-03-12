using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class MaterialController : Controller
{
    private readonly MaterialService _materialService;

    public MaterialController(MaterialService materialService)
    {
        _materialService = materialService;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetMaterialListQuery { Page = page, PageSize = pageSize };
        var result = await _materialService.GetMaterialListAsync(query, cancellationToken);
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMaterialViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMaterialViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new CreateMaterialCommand
            {
                MaterialName = model.MaterialName!,
                Unit = model.Unit,
                StandardRatePerUnit = model.StandardRatePerUnit,
                Description = model.Description
            };
            await _materialService.CreateMaterialAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var material = await _materialService.GetByIdAsync(id, cancellationToken);
        if (material == null)
            return NotFound();

        var model = new EditMaterialViewModel
        {
            MaterialId = material.MaterialId,
            MaterialName = material.MaterialName,
            Unit = material.Unit,
            StandardRatePerUnit = material.StandardRatePerUnit,
            Description = material.Description
        };
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditMaterialViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new UpdateMaterialCommand
            {
                MaterialId = model.MaterialId,
                MaterialName = model.MaterialName!,
                Unit = model.Unit,
                StandardRatePerUnit = model.StandardRatePerUnit,
                Description = model.Description
            };
            await _materialService.UpdateMaterialAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _materialService.DeleteMaterialAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
