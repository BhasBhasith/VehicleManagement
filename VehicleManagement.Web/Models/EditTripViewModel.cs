using System.ComponentModel.DataAnnotations;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Web.Models;

public class EditTripViewModel
{
    public int TripId { get; set; }

    [Required(ErrorMessage = "Driver name is required")]
    [StringLength(200)]
    [Display(Name = "Driver Name")]
    public string? DriverName { get; set; }

    [Required(ErrorMessage = "Vehicle name is required")]
    [StringLength(200)]
    [Display(Name = "Vehicle Name")]
    public string? VehicleName { get; set; }

    [Required(ErrorMessage = "Site location address is required")]
    [StringLength(500)]
    [Display(Name = "Site Location Address")]
    public string? SiteLocationAddress { get; set; }

    [Display(Name = "From Date")]
    [DataType(DataType.Date)]
    public DateTime? FromDate { get; set; }

    [Display(Name = "To Date")]
    [DataType(DataType.Date)]
    public DateTime? ToDate { get; set; }

    [Display(Name = "From Time")]
    [DataType(DataType.Time)]
    public TimeSpan? FromTime { get; set; }

    [Display(Name = "To Time")]
    [DataType(DataType.Time)]
    public TimeSpan? ToTime { get; set; }

    [Display(Name = "Material Type")]
    [StringLength(200)]
    public string? MaterialType { get; set; }

    [Display(Name = "Material Weight")]
    [Range(0, double.MaxValue)]
    public decimal? MaterialWeight { get; set; }

    [Display(Name = "Km Start")]
    [Range(0, double.MaxValue)]
    public decimal? KmStart { get; set; }

    [Display(Name = "Km End")]
    [Range(0, double.MaxValue)]
    public decimal? KmEnd { get; set; }

    [Display(Name = "Fuel Used")]
    [Range(0, double.MaxValue)]
    public decimal? FuelUsed { get; set; }

    [Display(Name = "Toll Charges")]
    [Range(0, double.MaxValue)]
    public decimal? TollCharges { get; set; }

    [Display(Name = "Extra Charges")]
    [Range(0, double.MaxValue)]
    public decimal? ExtraCharges { get; set; }

    [Display(Name = "Remarks")]
    [StringLength(500)]
    public string? Remarks { get; set; }

    [Display(Name = "Pay Rate")]
    [Range(0, double.MaxValue)]
    public decimal? PayRate { get; set; }

    [Display(Name = "Driver Advance Payment")]
    [Range(0, double.MaxValue)]
    public decimal? DriverAdvancePayment { get; set; }

    [Display(Name = "Driver Allowance")]
    [Range(0, double.MaxValue)]
    public decimal? DriverAllowance { get; set; }

    [Display(Name = "Client Bill Amount")]
    [Range(0, double.MaxValue)]
    public decimal? ClientBillAmount { get; set; }

    [Display(Name = "Payment Status")]
    public PaymentStatus PaymentStatus { get; set; }

    [Display(Name = "Invoice Number")]
    [StringLength(100)]
    public string? InvoiceNumber { get; set; }
}
