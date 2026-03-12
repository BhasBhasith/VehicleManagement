using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Commands;

public class UpdateProjectCommand
{
    public int ProjectId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientContactPerson { get; set; } = string.Empty;
    public string ClientPhoneNumber { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string SiteAddress { get; set; } = string.Empty;
    public string? GpsLocation { get; set; }
    public DateTime? AgreementDate { get; set; }
    public DateTime? ProjectEstimationFrom { get; set; }
    public DateTime? ProjectEstimationTo { get; set; }
    public decimal? ProjectEstimatedBudget { get; set; }
    public string? ProjectDescription { get; set; }
    public string ProjectManagerName { get; set; } = string.Empty;
    public string ProjectManagerContact { get; set; } = string.Empty;
    public string? ProjectTeamMembers { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public ProjectStatus ProjectStatus { get; set; }
}
