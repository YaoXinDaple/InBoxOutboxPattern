using Customer.Application.Customers;
using Customer.Infrastructure.Outbox;
using Customer.Infrastructure.Persistence;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// ConnectionStrings
var customerConn = configuration.GetConnectionString("Customer") ?? "Server=(localdb)\\MSSQLLocalDB;Database=InboxOutbox_Customer;Trusted_Connection=True;MultipleActiveResultSets=true";

// Services
builder.Services.AddControllers();

// EF Core
builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlServer(customerConn));

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateCustomerCommand>());

// MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username(configuration.GetValue<string>("RabbitMQ:Username") ?? "guest");
            h.Password(configuration.GetValue<string>("RabbitMQ:Password") ?? "guest");
        });
    });
});

// Quartz
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("OutboxPublisherJob");
    q.AddJob<OutboxPublisherJob>(opts => opts.WithIdentity(jobKey));
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("OutboxPublisherJob-trigger")
        .WithSimpleSchedule(x => x.WithIntervalInSeconds(5).RepeatForever()));
});

builder.Services.AddQuartzHostedService(opt =>
{
    opt.WaitForJobsToComplete = true;
});

var app = builder.Build();

// Auto-create for demo
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();
    db.Database.EnsureCreated();
}

app.MapControllers();

app.Run();
