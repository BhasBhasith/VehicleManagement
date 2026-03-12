using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Services;

public class MaterialService
{
    private readonly IMaterialRepository _materialRepository;

    public MaterialService(IMaterialRepository materialRepository)
    {
        _materialRepository = materialRepository;
    }

    public async Task<GetMaterialListResult> GetMaterialListAsync(GetMaterialListQuery query, CancellationToken cancellationToken = default)
    {
        var materials = await _materialRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _materialRepository.GetCountAsync(cancellationToken);

        var dtos = materials.Select(m => MapToDto(m));

        return new GetMaterialListResult
        {
            Materials = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<MaterialDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var material = await _materialRepository.GetByIdAsync(id, cancellationToken);
        return material == null ? null : MapToDto(material);
    }

    public async Task<int> CreateMaterialAsync(CreateMaterialCommand command, CancellationToken cancellationToken = default)
    {
        var material = new Material
        {
            MaterialName = command.MaterialName,
            Unit = command.Unit,
            StandardRatePerUnit = command.StandardRatePerUnit,
            Description = command.Description
        };

        var created = await _materialRepository.AddAsync(material, cancellationToken);
        return created.MaterialId;
    }

    public async Task UpdateMaterialAsync(UpdateMaterialCommand command, CancellationToken cancellationToken = default)
    {
        var material = await _materialRepository.GetByIdAsync(command.MaterialId, cancellationToken)
            ?? throw new InvalidOperationException($"Material with ID {command.MaterialId} not found.");

        material.MaterialName = command.MaterialName;
        material.Unit = command.Unit;
        material.StandardRatePerUnit = command.StandardRatePerUnit;
        material.Description = command.Description;

        await _materialRepository.UpdateAsync(material, cancellationToken);
    }

    public async Task DeleteMaterialAsync(int id, CancellationToken cancellationToken = default)
    {
        await _materialRepository.DeleteAsync(id, cancellationToken);
    }

    private static MaterialDto MapToDto(Material material)
    {
        return new MaterialDto
        {
            MaterialId = material.MaterialId,
            MaterialName = material.MaterialName,
            Unit = material.Unit,
            StandardRatePerUnit = material.StandardRatePerUnit,
            Description = material.Description
        };
    }
}
