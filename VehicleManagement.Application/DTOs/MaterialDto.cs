using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.DTOs;

public class MaterialDto
{
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public MaterialUnit Unit { get; set; }
    public decimal? StandardRatePerUnit { get; set; }
    public string? Description { get; set; }
}
