using FluxowTurns.Application.Contracts.Persistence;
using FluxowTurns.Domain.Entities;

namespace FluxowTurns.Tests.Fakes;

public sealed class FakeBookingRepository : IBookingRepository
{
    private readonly List<Booking> _bookings = [];

    public Task AddAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        _bookings.Add(booking);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        _bookings.Remove(booking);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByAvailabilityIdAsync(
        Guid availabilityId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _bookings.Any(b => b.AvailabilityId == availabilityId));
    }

    public Task<Booking?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _bookings.FirstOrDefault(b => b.Id == id));
    }

    public Task<IReadOnlyList<Booking>> GetByClientIdAsync(
        Guid clientId,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Booking> result =
            _bookings
                .Where(b => b.ClientId == clientId)
                .ToList();

        return Task.FromResult(result);
    }

    public Task UpdateAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public IReadOnlyList<Booking> Bookings => _bookings;
}