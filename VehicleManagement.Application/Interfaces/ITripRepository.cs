using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Application.Interfaces;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Trip>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<Trip> AddAsync(Trip trip, CancellationToken cancellationToken = default);
    Task UpdateAsync(Trip trip, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
