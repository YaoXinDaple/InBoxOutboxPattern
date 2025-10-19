using Customer.Domain.Entities;
using Customer.Domain.Events;
using Customer.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Customer.Infrastructure.Persistence;

public class CustomerDbContext : DbContext
{
    public const string Schema = "customer";

    public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
    {
    }

    public DbSet<Customer.Domain.Entities.Customer> Customers => Set<Customer.Domain.Entities.Customer>();
    public DbSet<DomainEventEntity> DomainEvents => Set<DomainEventEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Customer.Domain.Entities.Customer>(b =>
        {
            b.ToTable("Customers");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Email).HasMaxLength(200).IsRequired();
            b.Property(x => x.CreatedAt);
        });

        modelBuilder.Entity<DomainEventEntity>(b =>
        {
            b.ToTable("DomainEvents");
            b.HasKey(x => x.Id);
            b.Property(x => x.EventId).IsRequired();
            b.Property(x => x.Type).HasMaxLength(500).IsRequired();
            b.Property(x => x.Payload).IsRequired();
            b.Property(x => x.OccurredOn).IsRequired();
            b.Property(x => x.PublishedOn);
            b.Property(x => x.Error);
            b.HasIndex(x => new { x.PublishedOn });
            b.HasIndex(x => x.EventId).IsUnique();
        });
    }
}
