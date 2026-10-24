using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record CustmerInstallmentByVillageList(int VillageId) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustmerInstallmentByVillageListHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustmerInstallmentByVillageList, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustmerInstallmentByVillageList request, CancellationToken cancellationToken)
    {
        if(request.VillageId == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync($"يجب ادخال القرية...");

        var village = unitOfWork.Repository<Village>().GetById(request.VillageId);

        string villageName = string.Empty;
        if(village == null)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync($"لم يتم ايجاد القرية");

        villageName = village.ArabicName;

        List<CustomerInstallmentDto>? list = [.. unitOfWork.Repository<CustomerInstallment>().Entities
                .Include(x => x.Customer)
                .ThenInclude(x => x!.Village)
                .Include(i => i.Installments)!
                .ThenInclude(e => e.Employee)
                .Where(x => x.Customer!.VillageId == request.VillageId
                && !(x.IsDeleted || x.IsFinished))
                .Select(x => (CustomerInstallmentDto)x)];
        if(list.Count == 0)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync($"لا يوجد عملاء في {villageName}");
        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);
    }
}

