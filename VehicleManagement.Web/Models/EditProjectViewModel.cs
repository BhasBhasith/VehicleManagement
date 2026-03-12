using System.ComponentModel.DataAnnotations;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Web.Models;

public class EditProjectViewModel
{
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Client name is required")]
    [StringLength(200)]
    [Display(Name = "Client Name")]
    public string ClientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Client contact person is required")]
    [StringLength(200)]
    [Display(Name = "Client Contact Person")]
    public string ClientContactPerson { get; set; } = string.Empty;

    [Required(ErrorMessage = "Client phone number is required")]
    [StringLength(20)]
    [Display(Name = "Client Phone Number")]
    public string ClientPhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Client email is required")]
    [EmailAddress]
    [StringLength(200)]
    [Display(Name = "Client Email")]
    public string ClientEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project name is required")]
    [StringLength(200)]
    [Display(Name = "Project Name")]
    public string ProjectName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Site address is required")]
    [StringLength(500)]
    [Display(Name = "Site Address")]
    public string SiteAddress { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "GPS Location")]
    public string? GpsLocation { get; set; }

    [Display(Name = "Agreement Date")]
    [DataType(DataType.Date)]
    public DateTime? AgreementDate { get; set; }

    [Display(Name = "Project Estimation From")]
    [DataType(DataType.Date)]
    public DateTime? ProjectEstimationFrom { get; set; }

    [Display(Name = "Project Estimation To")]
    [DataType(DataType.Date)]
    public DateTime? ProjectEstimationTo { get; set; }

    [Display(Name = "Project Estimated Budget")]
    public decimal? ProjectEstimatedBudget { get; set; }

    [StringLength(2000)]
    [Display(Name = "Project Description")]
    public string? ProjectDescription { get; set; }

    [Required(ErrorMessage = "Project manager name is required")]
    [StringLength(200)]
    [Display(Name = "Project Manager Name")]
    public string ProjectManagerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project manager contact is required")]
    [StringLength(20)]
    [Display(Name = "Project Manager Contact")]
    public string ProjectManagerContact { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Project Team Members")]
    public string? ProjectTeamMembers { get; set; }

    [Display(Name = "Billing Cycle")]
    public BillingCycle BillingCycle { get; set; }

    [Display(Name = "Project Status")]
    public ProjectStatus ProjectStatus { get; set; }
}
