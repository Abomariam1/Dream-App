using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record CustmerInstallmentsByCustomer(int CustomerId) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustmerInstallmentsByCustomerHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustmerInstallmentsByCustomer, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustmerInstallmentsByCustomer request, CancellationToken cancellationToken)
    {
        List<CustomerInstallmentDto>? list = await unitOfWork.Repository<CustomerInstallment>().Entities
        .Include(x => x.Customer!)
        .ThenInclude(x => x.Village!)
        .Include(i => i.Installments!)
        .ThenInclude(e => e.Employee)
        .Where(x => x.CustomerId == request.CustomerId && !x.IsDeleted)
        .Select(x => (CustomerInstallmentDto)x)
        .ToListAsync(cancellationToken);
        if(list.Count == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync("فشل في جلب بيانات العملاء");
        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);

    }
}
