using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Zamzam.Application.Common;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Queries.GetAllCustomer;

public record GetAllCustomerQuery : IRequest<Result<List<CustomerLiteDto>>>;

internal class GetAllCustomerQueryHandler(IUnitOfWork unitOfWork, IMemoryCache cache) : IRequestHandler<GetAllCustomerQuery, Result<List<CustomerLiteDto>>>
{
    public async Task<Result<List<CustomerLiteDto>>> Handle(GetAllCustomerQuery request, CancellationToken cancellationToken)
    {
        if(cache.TryGetValue(CachKeys.CustomerLite, out List<CustomerLiteDto>? value) && value is not null)
        {
            return await Result<List<CustomerLiteDto>>.SuccessAsync(value);
        }
        List<CustomerLiteDto> cust = [.. unitOfWork.Repository<Customer>().Entities.Select(x => new CustomerLiteDto(x.Id, x.Name))];
        cache.Set(CachKeys.CustomerLite, cust);
        return await Result<List<CustomerLiteDto>>.SuccessAsync(cust);
    }
}
