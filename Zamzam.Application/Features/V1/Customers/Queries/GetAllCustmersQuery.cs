using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Customers.Queries;

public record GetAllCustmersQuery : IRequest<Result<List<CustomerDto>>>;
internal class GetAllCustmerDtoHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCustmersQuery, Result<List<CustomerDto>>>
{
    public async Task<Result<List<CustomerDto>>> Handle(GetAllCustmersQuery request, CancellationToken cancellationToken)
    {
        List<Customer>? customers = await unitOfWork.Repository<Customer>().Entities
             .Where(x => !x.IsDeleted)
             .Include(x => x.Village)
             .ToListAsync(cancellationToken: cancellationToken);
        List<CustomerDto>? result = [.. customers.ConvertAll(x => (CustomerDto)x)];
        return result != null ? await Result<List<CustomerDto>>.SuccessAsync(result)
        : await Result<List<CustomerDto>>.FailureAsync($"فشل في استرجاع العملاء");
    }
}
