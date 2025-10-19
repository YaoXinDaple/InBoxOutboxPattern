using System.Text.Json;
using Customer.Domain.Events;
using Customer.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Shared.Contracts;

namespace Customer.Infrastructure.Outbox;

public class OutboxPublisherJob : IJob
{
    private readonly CustomerDbContext _db;
    private readonly IPublishEndpoint _publisher;

    public OutboxPublisherJob(CustomerDbContext db, IPublishEndpoint publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var pending = await _db.DomainEvents
            .Where(x => x.PublishedOn == null)
            .OrderBy(x => x.Id)
            .Take(50)
            .ToListAsync(context.CancellationToken);

        foreach (var de in pending)
        {
            try
            {
                var evt = JsonSerializer.Deserialize<CustomerCreatedDomainEvent>(de.Payload);
                if (evt == null)
                    continue;

                var msg = new CustomerCreated(evt.EventId, evt.CustomerId, evt.Name, evt.Email, evt.OccurredOn);
                await _publisher.Publish(msg, context.CancellationToken);

                de.PublishedOn = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                de.Error = ex.Message;
            }
        }

        await _db.SaveChangesAsync(context.CancellationToken);
    }
}
