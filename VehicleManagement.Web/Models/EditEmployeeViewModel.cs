using System.ComponentModel.DataAnnotations;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Web.Models;

public class EditEmployeeViewModel
{
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Employee name is required")]
    [StringLength(200)]
    [Display(Name = "Employee Name")]
    public string? EmployeeName { get; set; }

    [Required(ErrorMessage = "Employee code is required")]
    [StringLength(50)]
    [Display(Name = "Employee Code")]
    public string? EmployeeCode { get; set; }

    [Required(ErrorMessage = "Mobile number is required")]
    [StringLength(20)]
    [Display(Name = "Mobile Number")]
    public string? MobileNumber { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    [StringLength(200)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Department")]
    public string? Department { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Designation")]
    public string? Designation { get; set; }

    [Required]
    [Display(Name = "Date of Joining")]
    [DataType(DataType.Date)]
    public DateTime DateOfJoining { get; set; }

    [Required]
    [Display(Name = "Employee Type")]
    public EmployeeType EmployeeType { get; set; }

    [Required]
    [StringLength(300)]
    [Display(Name = "Address Line 1")]
    public string? AddressLine1 { get; set; }

    [StringLength(300)]
    [Display(Name = "Address Line 2")]
    public string? AddressLine2 { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "City")]
    public string? City { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "State")]
    public string? State { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Pincode")]
    public string? Pincode { get; set; }

    [StringLength(50)]
    [Display(Name = "License Number")]
    public string? LicenseNumber { get; set; }

    [Display(Name = "License Expiry Date")]
    [DataType(DataType.Date)]
    public DateTime? LicenseExpiryDate { get; set; }

    [Display(Name = "Assigned Vehicle")]
    public int? AssignedVehicleId { get; set; }
}
