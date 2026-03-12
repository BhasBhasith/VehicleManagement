using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<GetEmployeeListResult> GetEmployeeListAsync(GetEmployeeListQuery query, CancellationToken cancellationToken = default)
    {
        var employees = await _employeeRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _employeeRepository.GetCountAsync(cancellationToken);

        var dtos = employees.Select(e => MapToDto(e));

        return new GetEmployeeListResult
        {
            Employees = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        return employee == null ? null : MapToDto(employee);
    }

    public async Task<int> CreateEmployeeAsync(CreateEmployeeCommand command, CancellationToken cancellationToken = default)
    {
        var employee = new Employee
        {
            EmployeeName = command.EmployeeName,
            EmployeeCode = command.EmployeeCode,
            MobileNumber = command.MobileNumber,
            Email = command.Email,
            Department = command.Department,
            Designation = command.Designation,
            DateOfJoining = command.DateOfJoining,
            EmployeeType = command.EmployeeType,
            AddressLine1 = command.AddressLine1,
            AddressLine2 = command.AddressLine2,
            City = command.City,
            State = command.State,
            Pincode = command.Pincode,
            LicenseNumber = command.LicenseNumber,
            LicenseExpiryDate = command.LicenseExpiryDate,
            AssignedVehicleId = command.AssignedVehicleId
        };

        var created = await _employeeRepository.AddAsync(employee, cancellationToken);
        return created.EmployeeId;
    }

    public async Task UpdateEmployeeAsync(UpdateEmployeeCommand command, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(command.EmployeeId, cancellationToken)
            ?? throw new InvalidOperationException($"Employee with ID {command.EmployeeId} not found.");

        employee.EmployeeName = command.EmployeeName;
        employee.EmployeeCode = command.EmployeeCode;
        employee.MobileNumber = command.MobileNumber;
        employee.Email = command.Email;
        employee.Department = command.Department;
        employee.Designation = command.Designation;
        employee.DateOfJoining = command.DateOfJoining;
        employee.EmployeeType = command.EmployeeType;
        employee.AddressLine1 = command.AddressLine1;
        employee.AddressLine2 = command.AddressLine2;
        employee.City = command.City;
        employee.State = command.State;
        employee.Pincode = command.Pincode;
        employee.LicenseNumber = command.LicenseNumber;
        employee.LicenseExpiryDate = command.LicenseExpiryDate;
        employee.AssignedVehicleId = command.AssignedVehicleId;

        await _employeeRepository.UpdateAsync(employee, cancellationToken);
    }

    public async Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
    {
        await _employeeRepository.DeleteAsync(id, cancellationToken);
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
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
    }
}
