using FluxowTurns.Application.Contracts.Persistence;
using FluxowTurns.Domain.Entities;


namespace FluxowTurns.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context; 
    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;

        public async Task AddAsync(
    Booking booking,
    CancellationToken cancellationToken = default)
        {
            await _context.Bookings.AddAsync(
                booking,
                cancellationToken);

            await _context.SaveChangesAsync(
                cancellationToken);
        }


    }
}