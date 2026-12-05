using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record CustomerInstallmentByPhoneQuery(string Phone) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustomerInstallmentByPhoneQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustomerInstallmentByPhoneQuery, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustomerInstallmentByPhoneQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<CustomerInstallment>().Entities
        .Include(x => x.Customer!)
        .ThenInclude(x => x.Village!)
        .Include(i => i.ProductInstallments!)
        .ThenInclude(e => e.Product!)
        .Include(i => i.ProductInstallments!)
        .ThenInclude(e => e.Installments)
        .Where(x => (x.Customer!.Phone1 == request.Phone || x.Customer!.Phone2 == request.Phone)
        && !x.IsDeleted)
        .Select(x => (CustomerInstallmentDto)x).ToListAsync(cancellationToken);
        if(list.Count == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync("فشل في جلب بيانات العملاء");
        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);

    }
}
