using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record CustmerInstallmentsByCustomer(Guid CustomerId) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustmerInstallmentsByCustomerHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustmerInstallmentsByCustomer, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustmerInstallmentsByCustomer request, CancellationToken cancellationToken)
    {
        List<CustomerInstallmentDto>? list = await unitOfWork.Repository<CustomerInstallment>().Entities
        .Include(x => x.Customer!)
        .ThenInclude(x => x.Village!)
        .Include(i => i.ProductInstallments!)
        .ThenInclude(e => e.Product!)
        .Include(i => i.ProductInstallments!)
        .ThenInclude(e => e.Installments)
        .Where(x => x.CustomerId == request.CustomerId && !x.IsDeleted)
        .Select(x => (CustomerInstallmentDto)x)
        .ToListAsync(cancellationToken);
        if(list.Count == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync("فشل في جلب بيانات العملاء");
        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);

    }
}
