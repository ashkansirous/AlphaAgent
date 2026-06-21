namespace AlphaAgent.Api.Common;

// Thrown by application services when a requested resource doesn't exist or
// isn't owned by the caller. Mapped to HTTP 404 at the endpoint boundary.
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
