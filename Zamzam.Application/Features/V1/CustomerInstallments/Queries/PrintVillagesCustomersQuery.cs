using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record PrintVillagesCustomersQuery(List<int> VillagesIds) : IRequest<Result<List<PrintVillagesCustomersDto>>>;
internal class PrintVillagesCustomersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<PrintVillagesCustomersQuery, Result<List<PrintVillagesCustomersDto>>>
{
    public async Task<Result<List<PrintVillagesCustomersDto>>> Handle(PrintVillagesCustomersQuery request, CancellationToken cancellationToken)
    {
        if(request.VillagesIds.Count == 0)
            return await Result<List<PrintVillagesCustomersDto>>.FailureAsync("يجب اختيار مناطق");
        DateTime current = DateTime.Now;
        DateTime orderDate = current.Day <= 20 ?
            new DateTime(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 20).Date
            : new DateTime(current.Year, current.Month, 20).Date;

        var result = unitOfWork.Repository<Customer>().Entities
                .Include(x => x.Village)
                .Join(request.VillagesIds,
                c => c.VillageId,
                v => v,
                (c, v) => new { c })
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Installments)
            .Where(x => x.Balance > 0),
            x => x.c.Id,
            x => x.CustomerId,
            (c, i) => new { c.c, i })
            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Installments)
            .Where(x => x.OrderDate < orderDate)
            .Select(x => new { x.OrderDate, x.CustomerId }),
            x => x.i.CustomerId,
            x => x.CustomerId,
            (cust, ord) => new { cust, ord })
            .Select(x => new PrintVillagesCustomersDto()
            {
                CustomerId = x.cust.c.Id,
                CustomerName = x.cust.c.Name,
                Address = !string.IsNullOrWhiteSpace(x.cust.c.Address1) ?
                string.IsNullOrWhiteSpace(x.cust.c.Address2) ?
                $"{x.cust.c.Address1}//{x.cust.c.Address2}" : $"{x.cust.c.Address1}" : $"{x.cust.c.Address2}",

                City = x.cust.c.Village!.ArabicName,
                Phone = !string.IsNullOrWhiteSpace(x.cust.c.Phone1) ?
                        !string.IsNullOrWhiteSpace(x.cust.c.Phone2) ?
                        $"{x.cust.c.Phone1},{x.cust.c.Phone2}" :
                            $"{x.cust.c.Phone1}"
                        : "",
                Notes = $"{x.cust.c.Notes}",
                InstallmentValue = x.cust.i.InstalmentValue,
                Remain = x.cust.i.Balance,
                LastPayed = x.cust.i.Installments != null && x.cust.i.Installments.Any() ? x.cust.i.Installments.Max(d => d.PayedOn) : x.ord.OrderDate

            }).ToList();
        return await Result<List<PrintVillagesCustomersDto>>.SuccessAsync([.. result.OrderBy(x => x.LastPayed)]);

    }
}
