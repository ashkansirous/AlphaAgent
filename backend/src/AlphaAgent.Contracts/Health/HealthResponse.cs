using AlphaAgent.Domain.Health;

namespace AlphaAgent.Contracts.Health;

// Status is serialized as a string at the API boundary via JsonStringEnumConverter.
public sealed record HealthResponse(HealthStatus Status);
