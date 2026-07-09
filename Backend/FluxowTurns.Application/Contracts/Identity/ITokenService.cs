namespace FluxowTurns.Application.Contracts.Identity;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(Guid userId);
}