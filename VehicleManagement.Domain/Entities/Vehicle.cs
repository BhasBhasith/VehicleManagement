using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Domain.Entities;

public class Vehicle
{
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public VehicleType VehicleType { get; set; }
    public decimal LoadCapacity { get; set; }
    public FuelType FuelType { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string VehicleNumber { get; set; } = string.Empty;
    public OwnerType OwnerType { get; set; }

    // Document Details
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? PollutionCertificateExpiry { get; set; }
    public DateTime? PermitValidityDate { get; set; }
    public DateTime? FitnessCertificateExpiry { get; set; }
    public DateTime? RoadTaxValidity { get; set; }

    // Other Details
    public decimal? OdometerReadingInitial { get; set; }
    public int? VehicleModelYear { get; set; }
    public string? AssignedDriver { get; set; }
}
