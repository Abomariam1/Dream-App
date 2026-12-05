using MediatR;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Customers.Queries;

public record GetCustomerByName(string Name) : IRequest<Result<CustomerDto>>;

internal class GetCustomerByNameHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerByName, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(GetCustomerByName request, CancellationToken cancellationToken)
    {
        Customer? cust = await unitOfWork.Repository<Customer>().GetByNameAsync(x => x.Name == request.Name);
        if(cust != null)
        {
            return await Result<CustomerDto>.SuccessAsync((CustomerDto)cust);
        }
        return await Result<CustomerDto>.FailureAsync($"لا يوجد عميل بهذا الاسم");
    }
}
