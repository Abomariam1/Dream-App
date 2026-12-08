using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record CollectorCustomersDistributionQuert(Guid CollectorId) : IRequest<Result<List<CollectorCustomerDistributionDto>>>;

public class CollectorCustomersDistributionQuertHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorCustomersDistributionQuert, Result<List<CollectorCustomerDistributionDto>>>
{
    public async Task<Result<List<CollectorCustomerDistributionDto>>> Handle(CollectorCustomersDistributionQuert request, CancellationToken cancellationToken)
    {
        var current = DateTime.Now;
        DateTime fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 11);
        DateTime toDate = new(current.Year, current.Month, 10);

        var result = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Customer)
            .Where(x => !x.IsReturned &&
            x.OrderDate >= fromDate && x.OrderDate <= toDate)
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities,
            x => x.CustomerId,
            x => x.CustomerId,
            (ord, ins) => new
            {
                Ord = ord,
                Inst = ins,
            })
            .Join(unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Village)
            .Where(x => x.CollectorId == request.CollectorId),
            x => x.Ord.Customer!.VillageId,
            x => x.VillageId,
            (inst, cv) => new CollectorCustomerDistributionDto
            {
                CustomerId = inst.Ord.CustomerId,
                CustomerName = inst.Ord.Customer!.Name,
                CustomerAddress = inst.Ord.Customer.Address1 ?? "",
                CustomerPhone = inst.Ord.Customer.Phone1 ?? "",
                Balance = inst.Inst.Balance,
                InstallmentValue = inst.Inst.InstalmentValue,
                LastPayment = inst.Inst.LastPayment,
                VillageName = cv.Village!.ArabicName
            })
            .ToList();



        return await Result<List<CollectorCustomerDistributionDto>>.SuccessAsync(result);
    }
}

