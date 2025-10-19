namespace Shared.Contracts;

public record CustomerCreated(
    Guid EventId,
    Guid CustomerId,
    string Name,
    string Email,
    DateTime OccurredOn
);
