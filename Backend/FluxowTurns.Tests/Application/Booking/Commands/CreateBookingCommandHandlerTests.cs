using FluxowTurns.Application.Features.Booking.Commands;
using FluxowTurns.Domain.Entities;
using FluxowTurns.Domain.Enums;
using FluxowTurns.Tests.Fakes;

namespace FluxowTurns.Tests.Application.Booking.Commands;

public class CreateBookingCommandHandlerTests
{
   [Fact]
public async Task Handle_WhenCommandIsValid_ShouldCreateBooking()
{
    // Arrange  Preparar todo
    var availabilityRepository = new FakeAvailabilityRepository();
    var bookingRepository = new FakeBookingRepository();
    var currentUserService = new FakeCurrentUserService();
    var dateTimeProvider = new FakeDateTimeProvider();

    
    dateTimeProvider.UtcNow = new DateTime(2026, 7, 10, 8, 0, 0);

    var handler = new CreateBookingCommandHandler(
        availabilityRepository,
        bookingRepository,
        currentUserService,
        dateTimeProvider);

    var availability = new Availability(
        new DateTime(2026, 7, 10, 9, 0, 0),
        new DateTime(2026, 7, 10, 10, 0, 0));

    await availabilityRepository.AddAsync(availability);

    var command = new CreateBookingCommand(availability.Id);

    // Act ejecuta el metodo 
    await handler.Handle(command);

    // Assert verificar el resultado 
    Assert.True(currentUserService.IsAuthenticated);
    Assert.Equal(AvailabilityStatus.Reserved, availability.Status);
    Assert.Single(bookingRepository.Bookings);
}
}