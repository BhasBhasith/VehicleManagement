using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Application.Services;

public class TripService
{
    private readonly ITripRepository _tripRepository;

    public TripService(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public async Task<GetTripListResult> GetTripListAsync(GetTripListQuery query, CancellationToken cancellationToken = default)
    {
        var trips = await _tripRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _tripRepository.GetCountAsync(cancellationToken);

        var dtos = trips.Select(t => MapToDto(t));

        return new GetTripListResult
        {
            Trips = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<TripDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var trip = await _tripRepository.GetByIdAsync(id, cancellationToken);
        return trip == null ? null : MapToDto(trip);
    }

    public async Task<int> CreateTripAsync(CreateTripCommand command, CancellationToken cancellationToken = default)
    {
        var trip = MapCommandToEntity(command);
        CalculateAutoFields(trip);
        var created = await _tripRepository.AddAsync(trip, cancellationToken);
        return created.TripId;
    }

    public async Task UpdateTripAsync(UpdateTripCommand command, CancellationToken cancellationToken = default)
    {
        var trip = await _tripRepository.GetByIdAsync(command.TripId, cancellationToken)
            ?? throw new InvalidOperationException($"Trip with ID {command.TripId} not found.");

        trip.DriverName = command.DriverName;
        trip.VehicleName = command.VehicleName;
        trip.SiteLocationAddress = command.SiteLocationAddress;
        trip.FromDate = command.FromDate;
        trip.ToDate = command.ToDate;
        trip.FromTime = command.FromTime;
        trip.ToTime = command.ToTime;
        trip.MaterialType = command.MaterialType;
        trip.MaterialWeight = command.MaterialWeight;
        trip.KmStart = command.KmStart;
        trip.KmEnd = command.KmEnd;
        trip.FuelUsed = command.FuelUsed;
        trip.TollCharges = command.TollCharges;
        trip.ExtraCharges = command.ExtraCharges;
        trip.Remarks = command.Remarks;
        trip.PayRate = command.PayRate;
        trip.DriverAdvancePayment = command.DriverAdvancePayment;
        trip.DriverAllowance = command.DriverAllowance;
        trip.ClientBillAmount = command.ClientBillAmount;
        trip.PaymentStatus = command.PaymentStatus;
        trip.InvoiceNumber = command.InvoiceNumber;

        CalculateAutoFields(trip);
        await _tripRepository.UpdateAsync(trip, cancellationToken);
    }

    public async Task DeleteTripAsync(int id, CancellationToken cancellationToken = default)
    {
        await _tripRepository.DeleteAsync(id, cancellationToken);
    }

    private static void CalculateAutoFields(Trip trip)
    {
        trip.TotalKmTravelled = trip.KmEnd.HasValue && trip.KmStart.HasValue
            ? trip.KmEnd.Value - trip.KmStart.Value
            : null;

        trip.FuelConsumption = trip.TotalKmTravelled.HasValue && trip.FuelUsed.HasValue && trip.FuelUsed.Value > 0
            ? trip.TotalKmTravelled.Value / trip.FuelUsed.Value
            : null;

        trip.TotalDriverPay = (trip.PayRate ?? 0) + (trip.DriverAllowance ?? 0) - (trip.DriverAdvancePayment ?? 0);
    }

    private static Trip MapCommandToEntity(CreateTripCommand command)
    {
        return new Trip
        {
            DriverName = command.DriverName,
            VehicleName = command.VehicleName,
            SiteLocationAddress = command.SiteLocationAddress,
            FromDate = command.FromDate,
            ToDate = command.ToDate,
            FromTime = command.FromTime,
            ToTime = command.ToTime,
            MaterialType = command.MaterialType,
            MaterialWeight = command.MaterialWeight,
            KmStart = command.KmStart,
            KmEnd = command.KmEnd,
            FuelUsed = command.FuelUsed,
            TollCharges = command.TollCharges,
            ExtraCharges = command.ExtraCharges,
            Remarks = command.Remarks,
            PayRate = command.PayRate,
            DriverAdvancePayment = command.DriverAdvancePayment,
            DriverAllowance = command.DriverAllowance,
            ClientBillAmount = command.ClientBillAmount,
            PaymentStatus = command.PaymentStatus,
            InvoiceNumber = command.InvoiceNumber
        };
    }

    private static TripDto MapToDto(Trip trip)
    {
        return new TripDto
        {
            TripId = trip.TripId,
            DriverName = trip.DriverName,
            VehicleName = trip.VehicleName,
            SiteLocationAddress = trip.SiteLocationAddress,
            FromDate = trip.FromDate,
            ToDate = trip.ToDate,
            FromTime = trip.FromTime,
            ToTime = trip.ToTime,
            MaterialType = trip.MaterialType,
            MaterialWeight = trip.MaterialWeight,
            KmStart = trip.KmStart,
            KmEnd = trip.KmEnd,
            TotalKmTravelled = trip.TotalKmTravelled,
            FuelUsed = trip.FuelUsed,
            FuelConsumption = trip.FuelConsumption,
            TollCharges = trip.TollCharges,
            ExtraCharges = trip.ExtraCharges,
            Remarks = trip.Remarks,
            PayRate = trip.PayRate,
            DriverAdvancePayment = trip.DriverAdvancePayment,
            DriverAllowance = trip.DriverAllowance,
            TotalDriverPay = trip.TotalDriverPay,
            ClientBillAmount = trip.ClientBillAmount,
            PaymentStatus = trip.PaymentStatus,
            InvoiceNumber = trip.InvoiceNumber
        };
    }
}
