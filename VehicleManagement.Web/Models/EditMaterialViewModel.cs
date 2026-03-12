using System.ComponentModel.DataAnnotations;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Web.Models;

public class EditMaterialViewModel
{
    public int MaterialId { get; set; }

    [Required(ErrorMessage = "Material name is required")]
    [StringLength(200)]
    [Display(Name = "Material Name")]
    public string? MaterialName { get; set; }

    [Required]
    [Display(Name = "Unit")]
    public MaterialUnit Unit { get; set; }

    [Display(Name = "Standard Rate per Unit")]
    [Range(0, double.MaxValue, ErrorMessage = "Standard rate must be positive")]
    public decimal? StandardRatePerUnit { get; set; }

    [Display(Name = "Description")]
    [StringLength(500)]
    public string? Description { get; set; }
}
