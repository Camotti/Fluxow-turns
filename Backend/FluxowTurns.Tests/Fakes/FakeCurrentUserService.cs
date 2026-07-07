using FluxowTurns.Application.Contracts.Identity;

namespace FluxowTurns.Tests.Fakes;

public sealed class FakeCurrentUserService : ICurrentUserService
{
    public Guid UserId {get;set;}=Guid.NewGuid();
    public bool IsAuthenticated {get;set;}=true;
}

