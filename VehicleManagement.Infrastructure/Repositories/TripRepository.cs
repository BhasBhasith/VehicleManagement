using Microsoft.EntityFrameworkCore;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Infrastructure.Data;

namespace VehicleManagement.Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
    private readonly AppDbContext _context;

    public TripRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Trip?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Trips.FindAsync([id], cancellationToken);
    }

    public async Task<IEnumerable<Trip>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Trips
            .OrderByDescending(t => t.TripId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Trips.CountAsync(cancellationToken);
    }

    public async Task<Trip> AddAsync(Trip trip, CancellationToken cancellationToken = default)
    {
        _context.Trips.Add(trip);
        await _context.SaveChangesAsync(cancellationToken);
        return trip;
    }

    public async Task UpdateAsync(Trip trip, CancellationToken cancellationToken = default)
    {
        _context.Trips.Update(trip);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var trip = await GetByIdAsync(id, cancellationToken);
        if (trip != null)
        {
            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
