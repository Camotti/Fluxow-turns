namespace FluxowTurns.Application.Common.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(String message) : base(message)
    {
        
    }
}