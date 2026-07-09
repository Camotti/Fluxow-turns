namespace FluxowTurns.Application.Contracts.Time;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
