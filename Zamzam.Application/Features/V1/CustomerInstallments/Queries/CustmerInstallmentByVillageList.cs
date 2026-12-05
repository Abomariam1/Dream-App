using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record CustmerInstallmentByVillageList(Guid VillageId) : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class CustmerInstallmentByVillageListHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustmerInstallmentByVillageList, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(CustmerInstallmentByVillageList request, CancellationToken cancellationToken)
    {
        if(request.VillageId == Guid.Empty)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync($"يجب ادخال القرية...");

        var village = unitOfWork.Repository<Village>().GetById(request.VillageId);

        string villageName = string.Empty;
        if(village == null)
            return await Result<List<CustomerInstallmentDto>>.FailureAsync($"لم يتم ايجاد القرية");

        villageName = village.ArabicName;

        List<CustomerInstallmentDto>? list = [.. unitOfWork.Repository<CustomerInstallment>().Entities
                .Include(x => x.Customer)
                .ThenInclude(x => x!.Village)
                .Include(i => i.ProductInstallments)
                .ThenInclude(e => e.Installments)
                .ThenInclude(x => x.Employee)
                .Include(x => x.ProductInstallments)
                .ThenInclude(x => x.Product)
                .Where(x => x.Customer!.VillageId == request.VillageId
                && !(x.IsDeleted || x.IsFinished)
                && !x.ProductInstallments.Any(x => x.IsDeleted))
                .Select(x => (CustomerInstallmentDto)x)];

        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(list);
    }
}

