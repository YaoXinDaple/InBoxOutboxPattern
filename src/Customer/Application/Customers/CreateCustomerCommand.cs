using MediatR;

namespace Customer.Application.Customers;

public record CreateCustomerCommand(string Name, string Email) : IRequest<Guid>;
