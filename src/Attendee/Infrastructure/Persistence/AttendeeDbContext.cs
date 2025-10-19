using Attendee.Infrastructure.Inbox;
using Microsoft.EntityFrameworkCore;

namespace Attendee.Infrastructure.Persistence;

public class AttendeeDbContext : DbContext
{
    public const string Schema = "attendee";

    public AttendeeDbContext(DbContextOptions<AttendeeDbContext> options) : base(options)
    {
    }

    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<InboxMessage>(b =>
        {
            b.ToTable("InboxMessages");
            b.HasKey(x => x.Id);
            b.Property(x => x.MessageId).IsRequired();
            b.Property(x => x.Type).HasMaxLength(500).IsRequired();
            b.Property(x => x.Payload).IsRequired();
            b.Property(x => x.ReceivedAt).IsRequired();
            b.Property(x => x.ProcessedAt);
            b.Property(x => x.Error);
            b.HasIndex(x => x.MessageId).IsUnique();
        });

        modelBuilder.Entity<ProcessedMessage>(b =>
        {
            b.ToTable("ProcessedMessages");
            b.HasKey(x => x.MessageId);
            b.Property(x => x.ProcessedAt).IsRequired();
        });
    }
}

public class ProcessedMessage
{
    public Guid MessageId { get; set; }
    public DateTime ProcessedAt { get; set; }
}
