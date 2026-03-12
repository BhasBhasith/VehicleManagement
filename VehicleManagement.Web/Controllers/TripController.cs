using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class TripController : Controller
{
    private readonly TripService _tripService;

    public TripController(TripService tripService)
    {
        _tripService = tripService;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetTripListQuery { Page = page, PageSize = pageSize };
        var result = await _tripService.GetTripListAsync(query, cancellationToken);
        return View("~/Views/VehicleOperation/Trip/Index.cshtml", result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View("~/Views/VehicleOperation/Trip/Create.cshtml", new CreateTripViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTripViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new CreateTripCommand
            {
                DriverName = model.DriverName!,
                VehicleName = model.VehicleName!,
                SiteLocationAddress = model.SiteLocationAddress!,
                FromDate = model.FromDate,
                ToDate = model.ToDate,
                FromTime = model.FromTime,
                ToTime = model.ToTime,
                MaterialType = model.MaterialType,
                MaterialWeight = model.MaterialWeight,
                KmStart = model.KmStart,
                KmEnd = model.KmEnd,
                FuelUsed = model.FuelUsed,
                TollCharges = model.TollCharges,
                ExtraCharges = model.ExtraCharges,
                Remarks = model.Remarks,
                PayRate = model.PayRate,
                DriverAdvancePayment = model.DriverAdvancePayment,
                DriverAllowance = model.DriverAllowance,
                ClientBillAmount = model.ClientBillAmount,
                PaymentStatus = model.PaymentStatus,
                InvoiceNumber = model.InvoiceNumber
            };
            await _tripService.CreateTripAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View("~/Views/VehicleOperation/Trip/Create.cshtml", model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var trip = await _tripService.GetByIdAsync(id, cancellationToken);
        if (trip == null)
            return NotFound();

        var model = new EditTripViewModel
        {
            TripId = trip.TripId,
            DriverName = trip.DriverName,
            VehicleName = trip.VehicleName,
            SiteLocationAddress = trip.SiteLocationAddress,
            FromDate = trip.FromDate,
            ToDate = trip.ToDate,
            FromTime = trip.FromTime,
            ToTime = trip.ToTime,
            MaterialType = trip.MaterialType,
            MaterialWeight = trip.MaterialWeight,
            KmStart = trip.KmStart,
            KmEnd = trip.KmEnd,
            FuelUsed = trip.FuelUsed,
            TollCharges = trip.TollCharges,
            ExtraCharges = trip.ExtraCharges,
            Remarks = trip.Remarks,
            PayRate = trip.PayRate,
            DriverAdvancePayment = trip.DriverAdvancePayment,
            DriverAllowance = trip.DriverAllowance,
            ClientBillAmount = trip.ClientBillAmount,
            PaymentStatus = trip.PaymentStatus,
            InvoiceNumber = trip.InvoiceNumber
        };
        return View("~/Views/VehicleOperation/Trip/Edit.cshtml", model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditTripViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new UpdateTripCommand
            {
                TripId = model.TripId,
                DriverName = model.DriverName!,
                VehicleName = model.VehicleName!,
                SiteLocationAddress = model.SiteLocationAddress!,
                FromDate = model.FromDate,
                ToDate = model.ToDate,
                FromTime = model.FromTime,
                ToTime = model.ToTime,
                MaterialType = model.MaterialType,
                MaterialWeight = model.MaterialWeight,
                KmStart = model.KmStart,
                KmEnd = model.KmEnd,
                FuelUsed = model.FuelUsed,
                TollCharges = model.TollCharges,
                ExtraCharges = model.ExtraCharges,
                Remarks = model.Remarks,
                PayRate = model.PayRate,
                DriverAdvancePayment = model.DriverAdvancePayment,
                DriverAllowance = model.DriverAllowance,
                ClientBillAmount = model.ClientBillAmount,
                PaymentStatus = model.PaymentStatus,
                InvoiceNumber = model.InvoiceNumber
            };
            await _tripService.UpdateTripAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View("~/Views/VehicleOperation/Trip/Edit.cshtml", model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _tripService.DeleteTripAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
