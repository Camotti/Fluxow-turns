using FluxowTurns.Application.Contracts.Time;

namespace FluxowTurns.Tests.Fakes;

public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow {get;set;}=
    new DateTime(2026, 7, 10, 8, 0, 0);
}