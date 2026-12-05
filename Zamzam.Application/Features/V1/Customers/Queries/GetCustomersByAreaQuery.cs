using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Customers.Queries;

public record GetCustomersByAreaQuery(Guid VillageId) : IRequest<Result<List<CustomerDto>>>;
internal class GetCustomersByAreaQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomersByAreaQuery, Result<List<CustomerDto>>>
{
    public async Task<Result<List<CustomerDto>>> Handle(GetCustomersByAreaQuery query, CancellationToken cancellationToken)
    {
        List<CustomerDto>? result = [.. unitOfWork.Repository<Customer>().Entities
            .Where(x => x.VillageId == query.VillageId)
            .Select(x =>  (CustomerDto)x)];

        return result != null ? await Result<List<CustomerDto>>.SuccessAsync(result)
            : await Result<List<CustomerDto>>.FailureAsync("خطاء");
    }
}
