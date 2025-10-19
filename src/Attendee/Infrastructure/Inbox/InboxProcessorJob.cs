using System.Text.Json;
using Attendee.Infrastructure.Inbox;
using Attendee.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Shared.Contracts;

namespace Attendee.Infrastructure.Inbox;

public class InboxProcessorJob : IJob
{
    private readonly AttendeeDbContext _db;

    public InboxProcessorJob(AttendeeDbContext db)
    {
        _db = db;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var pending = await _db.InboxMessages
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.Id)
            .Take(50)
            .ToListAsync(context.CancellationToken);

        foreach (var msg in pending)
        {
            try
            {
                // Idempotency: check if processed
                var exists = await _db.ProcessedMessages.FindAsync([msg.MessageId], context.CancellationToken);
                if (exists != null)
                {
                    msg.ProcessedAt = DateTime.UtcNow;
                    continue;
                }

                if (msg.Type == nameof(CustomerCreated))
                {
                    var payload = JsonSerializer.Deserialize<CustomerCreated>(msg.Payload);
                    // TODO: Do something, e.g., update read models
                }

                // mark processed
                _db.ProcessedMessages.Add(new ProcessedMessage
                {
                    MessageId = msg.MessageId,
                    ProcessedAt = DateTime.UtcNow
                });
                msg.ProcessedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                msg.Error = ex.Message;
            }
        }

        await _db.SaveChangesAsync(context.CancellationToken);
    }
}
