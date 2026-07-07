using FluxowTurns.Domain.Entities;

namespace FluxowTurns.Application.Contracts.Persistence;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync( Guid id, CancellationToken cancellationToken=default); 

    Task<IReadOnlyList<Booking>> GetByClientIdAsync( Guid clientId, CancellationToken cancellationToken=default);

    Task<bool> ExistsByAvailabilityIdAsync(Guid availabilityId, CancellationToken cancellationToken=default);

    Task AddAsync( Booking booking, CancellationToken cancellationToken=default);

    Task UpdateAsync(Booking booking, CancellationToken cancellationToken=default);

    Task DeleteAsync(Booking booking, CancellationToken cancellationToken=default);   
}