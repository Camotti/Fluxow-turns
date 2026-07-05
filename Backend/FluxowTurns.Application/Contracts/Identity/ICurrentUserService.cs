namespace FluxowTurns.Application.Contracts.Identity;

public interface ICurrentUserService
{
    Guid UserId {get;}
    bool IsAuthenticated {get;}
}