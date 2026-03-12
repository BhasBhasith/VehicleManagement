using System.ComponentModel.DataAnnotations;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Web.Models;

public class EditVehicleViewModel
{
    public int VehicleId { get; set; }

    [Required(ErrorMessage = "Vehicle name is required")]
    [StringLength(200)]
    [Display(Name = "Vehicle Name")]
    public string? VehicleName { get; set; }

    [Required]
    [Display(Name = "Vehicle Type")]
    public VehicleType VehicleType { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Load capacity must be positive")]
    [Display(Name = "Load Capacity")]
    public decimal LoadCapacity { get; set; }

    [Required]
    [Display(Name = "Fuel Type")]
    public FuelType FuelType { get; set; }

    [Required(ErrorMessage = "Registration number is required")]
    [StringLength(50)]
    [Display(Name = "Registration Number")]
    public string? RegistrationNumber { get; set; }

    [Required(ErrorMessage = "Vehicle number is required")]
    [StringLength(50)]
    [Display(Name = "Vehicle Number (Internal Code)")]
    public string? VehicleNumber { get; set; }

    [Required]
    [Display(Name = "Owner Type")]
    public OwnerType OwnerType { get; set; }

    [Display(Name = "Insurance Expiry Date")]
    [DataType(DataType.Date)]
    public DateTime? InsuranceExpiryDate { get; set; }

    [Display(Name = "Pollution Certificate Expiry")]
    [DataType(DataType.Date)]
    public DateTime? PollutionCertificateExpiry { get; set; }

    [Display(Name = "Permit Validity Date")]
    [DataType(DataType.Date)]
    public DateTime? PermitValidityDate { get; set; }

    [Display(Name = "Fitness Certificate Expiry")]
    [DataType(DataType.Date)]
    public DateTime? FitnessCertificateExpiry { get; set; }

    [Display(Name = "Road Tax Validity")]
    [DataType(DataType.Date)]
    public DateTime? RoadTaxValidity { get; set; }

    [Display(Name = "Initial Odometer Reading")]
    public decimal? OdometerReadingInitial { get; set; }

    [Display(Name = "Model Year")]
    [Range(1900, 2100)]
    public int? VehicleModelYear { get; set; }

    [Display(Name = "Assigned Driver")]
    [StringLength(200)]
    public string? AssignedDriver { get; set; }
}
