using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.DTOs;

public class TripDto
{
    public int TripId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string VehicleName { get; set; } = string.Empty;
    public string SiteLocationAddress { get; set; } = string.Empty;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public TimeSpan? FromTime { get; set; }
    public TimeSpan? ToTime { get; set; }
    public string? MaterialType { get; set; }
    public decimal? MaterialWeight { get; set; }
    public decimal? KmStart { get; set; }
    public decimal? KmEnd { get; set; }
    public decimal? TotalKmTravelled { get; set; }
    public decimal? FuelUsed { get; set; }
    public decimal? FuelConsumption { get; set; }
    public decimal? TollCharges { get; set; }
    public decimal? ExtraCharges { get; set; }
    public string? Remarks { get; set; }
    public decimal? PayRate { get; set; }
    public decimal? DriverAdvancePayment { get; set; }
    public decimal? DriverAllowance { get; set; }
    public decimal? TotalDriverPay { get; set; }
    public decimal? ClientBillAmount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? InvoiceNumber { get; set; }
}
