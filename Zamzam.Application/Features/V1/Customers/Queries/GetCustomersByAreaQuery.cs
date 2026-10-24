using MediatR;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Queries;

public record GetCustomersByAreaQuery(int VillageId) : IRequest<Result<List<CustomerDto>>>;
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
