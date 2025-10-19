using System.Text.Json;
using Attendee.Infrastructure.Inbox;
using Attendee.Infrastructure.Persistence;
using MassTransit;
using Shared.Contracts;

namespace Attendee.Application.Consumers;

public class CustomerCreatedConsumer : IConsumer<CustomerCreated>
{
    private readonly AttendeeDbContext _db;

    public CustomerCreatedConsumer(AttendeeDbContext db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<CustomerCreated> context)
    {
        // Persist to Inbox (idempotent by unique index)
        var inbox = new InboxMessage
        {
            MessageId = context.Message.EventId,
            Type = nameof(CustomerCreated),
            Payload = JsonSerializer.Serialize(context.Message),
            ReceivedAt = DateTime.UtcNow
        };

        try
        {
            _db.InboxMessages.Add(inbox);
            await _db.SaveChangesAsync(context.CancellationToken);
        }
        catch
        {
            // Unique index prevents duplicates
        }
    }
}
