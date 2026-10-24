using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record CustomerInstallmentByPhoneQuery(string Phone) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustomerInstallmentByPhoneQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustomerInstallmentByPhoneQuery, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustomerInstallmentByPhoneQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<CustomerInstallment>().Entities
        .Include(x => x.Customer)
        .ThenInclude(x => x!.Village)
        .Include(i => i.Installments)!
        .ThenInclude(e => e.Employee)
        .Where(x => (x.Customer!.Phone1 == request.Phone || x.Customer!.Phone2 == request.Phone)
        && !x.IsDeleted)
        .Select(x => (CustomerInstallmentDto)x).ToListAsync(cancellationToken);
        if(list.Count == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync("فشل في جلب بيانات العملاء");
        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);

    }
}
