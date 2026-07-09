using FluxowTurns.Application.Common.Exceptions;
using FluxowTurns.Application.Contracts.Identity;
using FluxowTurns.Application.Contracts.Persistence;
using FluxowTurns.Application.Contracts.Time;
using BookingEntity = FluxowTurns.Domain.Entities.Booking;

namespace FluxowTurns.Application.Features.Booking.Commands;

public sealed class CreateBookingCommandHandler
{
    private readonly IAvailabilityRepository _availabilityRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateBookingCommandHandler(
        IAvailabilityRepository availabilityRepository,
        IBookingRepository bookingRepository,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _availabilityRepository = availabilityRepository;
        _bookingRepository = bookingRepository;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(CreateBookingCommand command)
    {
       var availability= await _availabilityRepository.GetByIdAsync( command.AvailabilityId);
       
        // Console.WriteLine($"IsAuthenticated: {_currentUserService.IsAuthenticated}");
        // Console.WriteLine($"UserId: {_currentUserService.UserId}");
        
        if (availability is null)
        {
            throw new NotFoundException("Availability not found");
        }

        if (availability.StartAt <= _dateTimeProvider.UtcNow)
        {
            throw new InvalidOperationException("Past availabilities cannot be reserved");
        }

        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("Authentication is required");
        }

        // new alias to avoid compiler confusion a good practice , reference the new booking entity as booking in the using . 
        var booking = new BookingEntity(
        _currentUserService.UserId,
        availability.Id,
        _dateTimeProvider.UtcNow);

        // Domain changes the state 
        availability.Reserve();

        // persistimos
        await _bookingRepository.AddAsync(booking);
        await _availabilityRepository.UpdateAsync(availability);

    }

        
}