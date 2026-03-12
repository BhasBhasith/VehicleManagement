using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Commands;

public class CreateMaterialCommand
{
    public string MaterialName { get; set; } = string.Empty;
    public MaterialUnit Unit { get; set; }
    public decimal? StandardRatePerUnit { get; set; }
    public string? Description { get; set; }
}
