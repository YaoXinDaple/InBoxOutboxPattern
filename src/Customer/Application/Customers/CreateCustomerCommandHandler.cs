using System.Text.Json;
using Customer.Domain.Entities;
using Customer.Domain.Events;
using Customer.Infrastructure.Outbox;
using Customer.Infrastructure.Persistence;
using MediatR;

namespace Customer.Application.Customers;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly CustomerDbContext _db;

    public CreateCustomerCommandHandler(CustomerDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = new Customer.Domain.Entities.Customer(request.Name, request.Email);
        await _db.Customers.AddAsync(entity, cancellationToken);

        var evt = new CustomerCreatedDomainEvent(Guid.NewGuid(), entity.Id, entity.Name, entity.Email, DateTime.UtcNow);
        var outbox = new DomainEventEntity
        {
            EventId = evt.EventId,
            Type = typeof(CustomerCreatedDomainEvent).FullName!,
            Payload = JsonSerializer.Serialize(evt),
            OccurredOn = evt.OccurredOn
        };
        await _db.DomainEvents.AddAsync(outbox, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
