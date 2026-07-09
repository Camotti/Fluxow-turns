using FluxowTurns.Application.Contracts.Persistence;
using FluxowTurns.Domain.Entities;

namespace FluxowTurns.Tests.Fakes;

public sealed class FakeAvailabilityRepository : IAvailabilityRepository
{
    private readonly List<Availability> _availabilities = [];

    public Task AddAsync(
        Availability availability,
        CancellationToken cancellationToken = default)
    {
        _availabilities.Add(availability);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        Availability availability,
        CancellationToken cancellationToken = default)
    {
        _availabilities.Remove(availability);
        return Task.CompletedTask;
    }

    public Task<Availability?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _availabilities.FirstOrDefault(a => a.Id == id));
    }

    public Task<IReadOnlyList<Availability>> GetAvailableAsync(
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Availability> result =
            _availabilities
                .Where(a => a.StartAt.Date == date.Date)
                .ToList();

        return Task.FromResult(result);
    }

    public Task UpdateAsync(
        Availability availability,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}