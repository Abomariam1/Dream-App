using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Sales.Handlers;

public record CreateSalesCustomerCommand(CustomerDto Customer) : IRequest<Customer>;

internal class CreateSalesCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateSalesCustomerCommand, Customer>
{
    public Task<Customer> Handle(CreateSalesCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer();
        // Check if the customer is null or empty
        if(request.Customer != null && request.Customer.CustomerId == Guid.Empty)
        {
            customer = unitOfWork.Repository<Customer>().Entities
                .FirstOrDefault(x => x.Id == request.Customer.CustomerId);

            // Ensure nullability is handled correctly
            return Task.FromResult(customer ?? new Customer());
        }
        // Create a new customer object
        customer = new Customer()
        {
            Name = request.Customer!.CustomerName,
            Phone1 = request.Customer.Phone1,
            Phone2 = request.Customer.Phone2,
            Address1 = request.Customer.Address1,
            Address2 = request.Customer.Address2,
            NationalCardId = request.Customer.NationalCardId,
            Notes = request.Customer.Notes,
            IsProplem = false,
            VillageId = request.Customer.VillageId,
            CreatedBy = request.Customer.CreatedBy, // Replace with actual user ID
        };
        return Task.FromResult(customer);
    }
}
