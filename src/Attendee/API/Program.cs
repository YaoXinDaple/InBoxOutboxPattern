using Attendee.Application.Consumers;
using Attendee.Infrastructure.Inbox;
using Attendee.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// ConnectionStrings
var attendeeConn = configuration.GetConnectionString("Attendee") ?? "Server=(localdb)\\MSSQLLocalDB;Database=InboxOutbox_Attendee;Trusted_Connection=True;MultipleActiveResultSets=true";

// Add services to the container.
builder.Services.AddControllers();

// EF Core
builder.Services.AddDbContext<AttendeeDbContext>(options =>
    options.UseSqlServer(attendeeConn));

// MassTransit + RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<CustomerCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username(configuration.GetValue<string>("RabbitMQ:Username") ?? "guest");
            h.Password(configuration.GetValue<string>("RabbitMQ:Password") ?? "guest");
        });

        cfg.ReceiveEndpoint("attendee-customer-created", e =>
        {
            e.ConfigureConsumer<CustomerCreatedConsumer>(context);
        });
    });
});

// Quartz
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("InboxProcessorJob");
    q.AddJob<InboxProcessorJob>(opts => opts.WithIdentity(jobKey));
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("InboxProcessorJob-trigger")
        .WithSimpleSchedule(x => x.WithIntervalInSeconds(5).RepeatForever()));
});

builder.Services.AddQuartzHostedService(opt => { opt.WaitForJobsToComplete = true; });

var app = builder.Build();

// Auto-create for demo
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AttendeeDbContext>();
    db.Database.EnsureCreated();
}

app.MapControllers();

app.Run();
