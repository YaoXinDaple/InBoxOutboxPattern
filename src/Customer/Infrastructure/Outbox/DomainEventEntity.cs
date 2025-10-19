namespace Customer.Infrastructure.Outbox;

public class DomainEventEntity
{
    public long Id { get; set; }
    public Guid EventId { get; set; }
    public string Type { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public DateTime OccurredOn { get; set; }
    public DateTime? PublishedOn { get; set; }
    public string? Error { get; set; }
}
