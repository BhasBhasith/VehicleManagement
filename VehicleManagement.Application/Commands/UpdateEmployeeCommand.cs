using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Commands;

public class UpdateEmployeeCommand
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public DateTime DateOfJoining { get; set; }
    public EmployeeType EmployeeType { get; set; }

    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;

    public string? LicenseNumber { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public int? AssignedVehicleId { get; set; }
}
