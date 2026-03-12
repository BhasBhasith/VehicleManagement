using VehicleManagement.Application.DTOs;

namespace VehicleManagement.Application.Queries;

public class GetProjectListQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetProjectListResult
{
    public IEnumerable<ProjectDto> Projects { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
