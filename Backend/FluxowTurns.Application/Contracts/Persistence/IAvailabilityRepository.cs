using FluxowTurns.Domain.Entities;

namespace FluxowTurns.Application.Contracts.Persistence;

public interface IAvailabilityRepository
{
    Task<Availability?> GetByIdAsync(Guid id, CancellationToken cancellationToken=default);

    Task<IReadOnlyList<Availability>> GetAvailableAsync(DateTime date, CancellationToken cancellationToken=default);

    Task AddAsync( Availability availability, CancellationToken cancellationToken=default);
    
    Task UpdateAsync( Availability availability, CancellationToken cancellationToken=default);

    Task DeleteAsync( Availability availability, CancellationToken cancellationToken=default);

}
