namespace Customer.Domain.Events;

public record CustomerCreatedDomainEvent(Guid EventId, Guid CustomerId, string Name, string Email, DateTime OccurredOn);
