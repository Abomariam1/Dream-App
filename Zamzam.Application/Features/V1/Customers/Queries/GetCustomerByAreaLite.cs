using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Customers.Queries;

public record GetCustomerByAreaLite(Guid AreaId) : IRequest<Result<List<CustomerLiteDto>>>;

internal class GetCustomerByAreaLiteHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerByAreaLite, Result<List<CustomerLiteDto>>>
{
    public async Task<Result<List<CustomerLiteDto>>> Handle(GetCustomerByAreaLite request, CancellationToken cancellationToken)
    {
        List<CustomerLiteDto>? result = [.. unitOfWork.Repository<Customer>().Entities
            .Where(x => x.VillageId == request.AreaId)
            .Select(x =>  new CustomerLiteDto(x.Id,x.Name))];

        return result != null ? await Result<List<CustomerLiteDto>>.SuccessAsync(result)
            : await Result<List<CustomerLiteDto>>.FailureAsync("خطاء");

    }
}
