using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Services;

public class ProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<GetProjectListResult> GetProjectListAsync(GetProjectListQuery query, CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _projectRepository.GetCountAsync(cancellationToken);

        var dtos = projects.Select(p => MapToDto(p));

        return new GetProjectListResult
        {
            Projects = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<ProjectDto?> GetProjectById(int id, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
        return project == null ? null : MapToDto(project);
    }

    public async Task<int> CreateProject(CreateProjectCommand command, CancellationToken cancellationToken = default)
    {
        var project = new Project
        {
            ClientName = command.ClientName,
            ClientContactPerson = command.ClientContactPerson,
            ClientPhoneNumber = command.ClientPhoneNumber,
            ClientEmail = command.ClientEmail,
            ProjectName = command.ProjectName,
            SiteAddress = command.SiteAddress,
            GpsLocation = command.GpsLocation,
            AgreementDate = command.AgreementDate,
            ProjectEstimationFrom = command.ProjectEstimationFrom,
            ProjectEstimationTo = command.ProjectEstimationTo,
            ProjectEstimatedBudget = command.ProjectEstimatedBudget,
            ProjectDescription = command.ProjectDescription,
            ProjectManagerName = command.ProjectManagerName,
            ProjectManagerContact = command.ProjectManagerContact,
            ProjectTeamMembers = command.ProjectTeamMembers,
            BillingCycle = command.BillingCycle,
            ProjectStatus = command.ProjectStatus
        };

        var created = await _projectRepository.AddAsync(project, cancellationToken);
        return created.ProjectId;
    }

    public async Task UpdateProject(UpdateProjectCommand command, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new InvalidOperationException($"Project with ID {command.ProjectId} not found.");

        project.ClientName = command.ClientName;
        project.ClientContactPerson = command.ClientContactPerson;
        project.ClientPhoneNumber = command.ClientPhoneNumber;
        project.ClientEmail = command.ClientEmail;
        project.ProjectName = command.ProjectName;
        project.SiteAddress = command.SiteAddress;
        project.GpsLocation = command.GpsLocation;
        project.AgreementDate = command.AgreementDate;
        project.ProjectEstimationFrom = command.ProjectEstimationFrom;
        project.ProjectEstimationTo = command.ProjectEstimationTo;
        project.ProjectEstimatedBudget = command.ProjectEstimatedBudget;
        project.ProjectDescription = command.ProjectDescription;
        project.ProjectManagerName = command.ProjectManagerName;
        project.ProjectManagerContact = command.ProjectManagerContact;
        project.ProjectTeamMembers = command.ProjectTeamMembers;
        project.BillingCycle = command.BillingCycle;
        project.ProjectStatus = command.ProjectStatus;

        await _projectRepository.UpdateAsync(project, cancellationToken);
    }

    public async Task DeleteProject(int id, CancellationToken cancellationToken = default)
    {
        await _projectRepository.DeleteAsync(id, cancellationToken);
    }

    private static ProjectDto MapToDto(Project project)
    {
        return new ProjectDto
        {
            ProjectId = project.ProjectId,
            ClientName = project.ClientName,
            ClientContactPerson = project.ClientContactPerson,
            ClientPhoneNumber = project.ClientPhoneNumber,
            ClientEmail = project.ClientEmail,
            ProjectName = project.ProjectName,
            SiteAddress = project.SiteAddress,
            GpsLocation = project.GpsLocation,
            AgreementDate = project.AgreementDate,
            ProjectEstimationFrom = project.ProjectEstimationFrom,
            ProjectEstimationTo = project.ProjectEstimationTo,
            ProjectEstimatedBudget = project.ProjectEstimatedBudget,
            ProjectDescription = project.ProjectDescription,
            ProjectManagerName = project.ProjectManagerName,
            ProjectManagerContact = project.ProjectManagerContact,
            ProjectTeamMembers = project.ProjectTeamMembers,
            BillingCycle = project.BillingCycle,
            ProjectStatus = project.ProjectStatus
        };
    }
}
