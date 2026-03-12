using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Services;

public class VehicleService
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleService(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<GetVehicleListResult> GetVehicleListAsync(GetVehicleListQuery query, CancellationToken cancellationToken = default)
    {
        var vehicles = await _vehicleRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _vehicleRepository.GetCountAsync(cancellationToken);

        var dtos = vehicles.Select(v => MapToDto(v));

        return new GetVehicleListResult
        {
            Vehicles = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<VehicleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
        return vehicle == null ? null : MapToDto(vehicle);
    }

    public async Task<int> CreateVehicleAsync(CreateVehicleCommand command, CancellationToken cancellationToken = default)
    {
        var vehicle = new Vehicle
        {
            VehicleName = command.VehicleName,
            VehicleType = command.VehicleType,
            LoadCapacity = command.LoadCapacity,
            FuelType = command.FuelType,
            RegistrationNumber = command.RegistrationNumber,
            VehicleNumber = command.VehicleNumber,
            OwnerType = command.OwnerType,
            InsuranceExpiryDate = command.InsuranceExpiryDate,
            PollutionCertificateExpiry = command.PollutionCertificateExpiry,
            PermitValidityDate = command.PermitValidityDate,
            FitnessCertificateExpiry = command.FitnessCertificateExpiry,
            RoadTaxValidity = command.RoadTaxValidity,
            OdometerReadingInitial = command.OdometerReadingInitial,
            VehicleModelYear = command.VehicleModelYear,
            AssignedDriver = command.AssignedDriver
        };

        var created = await _vehicleRepository.AddAsync(vehicle, cancellationToken);
        return created.VehicleId;
    }

    public async Task UpdateVehicleAsync(UpdateVehicleCommand command, CancellationToken cancellationToken = default)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(command.VehicleId, cancellationToken)
            ?? throw new InvalidOperationException($"Vehicle with ID {command.VehicleId} not found.");

        vehicle.VehicleName = command.VehicleName;
        vehicle.VehicleType = command.VehicleType;
        vehicle.LoadCapacity = command.LoadCapacity;
        vehicle.FuelType = command.FuelType;
        vehicle.RegistrationNumber = command.RegistrationNumber;
        vehicle.VehicleNumber = command.VehicleNumber;
        vehicle.OwnerType = command.OwnerType;
        vehicle.InsuranceExpiryDate = command.InsuranceExpiryDate;
        vehicle.PollutionCertificateExpiry = command.PollutionCertificateExpiry;
        vehicle.PermitValidityDate = command.PermitValidityDate;
        vehicle.FitnessCertificateExpiry = command.FitnessCertificateExpiry;
        vehicle.RoadTaxValidity = command.RoadTaxValidity;
        vehicle.OdometerReadingInitial = command.OdometerReadingInitial;
        vehicle.VehicleModelYear = command.VehicleModelYear;
        vehicle.AssignedDriver = command.AssignedDriver;

        await _vehicleRepository.UpdateAsync(vehicle, cancellationToken);
    }

    public async Task DeleteVehicleAsync(int id, CancellationToken cancellationToken = default)
    {
        await _vehicleRepository.DeleteAsync(id, cancellationToken);
    }

    private static VehicleDto MapToDto(Vehicle vehicle)
    {
        return new VehicleDto
        {
            VehicleId = vehicle.VehicleId,
            VehicleName = vehicle.VehicleName,
            VehicleType = vehicle.VehicleType,
            LoadCapacity = vehicle.LoadCapacity,
            FuelType = vehicle.FuelType,
            RegistrationNumber = vehicle.RegistrationNumber,
            VehicleNumber = vehicle.VehicleNumber,
            OwnerType = vehicle.OwnerType,
            InsuranceExpiryDate = vehicle.InsuranceExpiryDate,
            PollutionCertificateExpiry = vehicle.PollutionCertificateExpiry,
            PermitValidityDate = vehicle.PermitValidityDate,
            FitnessCertificateExpiry = vehicle.FitnessCertificateExpiry,
            RoadTaxValidity = vehicle.RoadTaxValidity,
            OdometerReadingInitial = vehicle.OdometerReadingInitial,
            VehicleModelYear = vehicle.VehicleModelYear,
            AssignedDriver = vehicle.AssignedDriver
        };
    }
}
