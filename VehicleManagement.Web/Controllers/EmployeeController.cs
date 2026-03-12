using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class EmployeeController : Controller
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetEmployeeListQuery { Page = page, PageSize = pageSize };
        var result = await _employeeService.GetEmployeeListAsync(query, cancellationToken);
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateEmployeeViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateEmployeeViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new CreateEmployeeCommand
            {
                EmployeeName = model.EmployeeName!,
                EmployeeCode = model.EmployeeCode!,
                MobileNumber = model.MobileNumber!,
                Email = model.Email!,
                Department = model.Department!,
                Designation = model.Designation!,
                DateOfJoining = model.DateOfJoining,
                EmployeeType = model.EmployeeType,
                AddressLine1 = model.AddressLine1!,
                AddressLine2 = model.AddressLine2,
                City = model.City!,
                State = model.State!,
                Pincode = model.Pincode!,
                LicenseNumber = model.LicenseNumber,
                LicenseExpiryDate = model.LicenseExpiryDate,
                AssignedVehicleId = model.AssignedVehicleId
            };
            await _employeeService.CreateEmployeeAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeService.GetByIdAsync(id, cancellationToken);
        if (employee == null)
            return NotFound();

        var model = new EditEmployeeViewModel
        {
            EmployeeId = employee.EmployeeId,
            EmployeeName = employee.EmployeeName,
            EmployeeCode = employee.EmployeeCode,
            MobileNumber = employee.MobileNumber,
            Email = employee.Email,
            Department = employee.Department,
            Designation = employee.Designation,
            DateOfJoining = employee.DateOfJoining,
            EmployeeType = employee.EmployeeType,
            AddressLine1 = employee.AddressLine1,
            AddressLine2 = employee.AddressLine2,
            City = employee.City,
            State = employee.State,
            Pincode = employee.Pincode,
            LicenseNumber = employee.LicenseNumber,
            LicenseExpiryDate = employee.LicenseExpiryDate,
            AssignedVehicleId = employee.AssignedVehicleId
        };
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditEmployeeViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var command = new UpdateEmployeeCommand
            {
                EmployeeId = model.EmployeeId,
                EmployeeName = model.EmployeeName!,
                EmployeeCode = model.EmployeeCode!,
                MobileNumber = model.MobileNumber!,
                Email = model.Email!,
                Department = model.Department!,
                Designation = model.Designation!,
                DateOfJoining = model.DateOfJoining,
                EmployeeType = model.EmployeeType,
                AddressLine1 = model.AddressLine1!,
                AddressLine2 = model.AddressLine2,
                City = model.City!,
                State = model.State!,
                Pincode = model.Pincode!,
                LicenseNumber = model.LicenseNumber,
                LicenseExpiryDate = model.LicenseExpiryDate,
                AssignedVehicleId = model.AssignedVehicleId
            };
            await _employeeService.UpdateEmployeeAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _employeeService.DeleteEmployeeAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
