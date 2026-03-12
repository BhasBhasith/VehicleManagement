using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class VehicleController : Controller
{
    private readonly VehicleService _vehicleService;

    public VehicleController(VehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetVehicleListQuery { Page = page, PageSize = pageSize };
        var result = await _vehicleService.GetVehicleListAsync(query, cancellationToken);
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateVehicleViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVehicleViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new CreateVehicleCommand
            {
                VehicleName = model.VehicleName!,
                VehicleType = model.VehicleType,
                LoadCapacity = model.LoadCapacity,
                FuelType = model.FuelType,
                RegistrationNumber = model.RegistrationNumber!,
                VehicleNumber = model.VehicleNumber!,
                OwnerType = model.OwnerType,
                InsuranceExpiryDate = model.InsuranceExpiryDate,
                PollutionCertificateExpiry = model.PollutionCertificateExpiry,
                PermitValidityDate = model.PermitValidityDate,
                FitnessCertificateExpiry = model.FitnessCertificateExpiry,
                RoadTaxValidity = model.RoadTaxValidity,
                OdometerReadingInitial = model.OdometerReadingInitial,
                VehicleModelYear = model.VehicleModelYear,
                AssignedDriver = model.AssignedDriver
            };
            await _vehicleService.CreateVehicleAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id, cancellationToken);
        if (vehicle == null)
            return NotFound();

        var model = new EditVehicleViewModel
        {
            VehicleId = vehicle.VehicleId,
            VehicleName = vehicle.VehicleName,
            VehicleType = vehicle.VehicleType,
            LoadCapacity = vehicle.LoadCapacity,
            FuelType = vehicle.FuelType,
            RegistrationNumber = vehicle.RegistrationNumber,
            VehicleNumber = vehicle.VehicleNumber,
            OwnerType = vehicle.OwnerType,
            InsuranceExpiryDate = vehicle.InsuranceExpiryDate,
            PollutionCertificateExpiry = vehicle.PollutionCertificateExpiry,
            PermitValidityDate = vehicle.PermitValidityDate,
            FitnessCertificateExpiry = vehicle.FitnessCertificateExpiry,
            RoadTaxValidity = vehicle.RoadTaxValidity,
            OdometerReadingInitial = vehicle.OdometerReadingInitial,
            VehicleModelYear = vehicle.VehicleModelYear,
            AssignedDriver = vehicle.AssignedDriver
        };
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditVehicleViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new UpdateVehicleCommand
            {
                VehicleId = model.VehicleId,
                VehicleName = model.VehicleName!,
                VehicleType = model.VehicleType,
                LoadCapacity = model.LoadCapacity,
                FuelType = model.FuelType,
                RegistrationNumber = model.RegistrationNumber!,
                VehicleNumber = model.VehicleNumber!,
                OwnerType = model.OwnerType,
                InsuranceExpiryDate = model.InsuranceExpiryDate,
                PollutionCertificateExpiry = model.PollutionCertificateExpiry,
                PermitValidityDate = model.PermitValidityDate,
                FitnessCertificateExpiry = model.FitnessCertificateExpiry,
                RoadTaxValidity = model.RoadTaxValidity,
                OdometerReadingInitial = model.OdometerReadingInitial,
                VehicleModelYear = model.VehicleModelYear,
                AssignedDriver = model.AssignedDriver
            };
            await _vehicleService.UpdateVehicleAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _vehicleService.DeleteVehicleAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
