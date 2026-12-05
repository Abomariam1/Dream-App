using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record PrintVillagesCustomersQuery(List<Guid> VillagesIds) : IRequest<Result<List<PrintVillagesCustomersDto>>>;
internal class PrintVillagesCustomersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<PrintVillagesCustomersQuery, Result<List<PrintVillagesCustomersDto>>>
{
    public async Task<Result<List<PrintVillagesCustomersDto>>> Handle(PrintVillagesCustomersQuery request, CancellationToken cancellationToken)
    {
        if(request.VillagesIds.Count == 0)
            return await Result<List<PrintVillagesCustomersDto>>.FailureAsync("يجب اختيار مناطق");
        DateTime current = DateTime.Now;
        DateTime orderDate = current.Day <= 15 ?
            new DateTime(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 20).Date
            : new DateTime(current.Year, current.Month, 14).Date;

        var result = unitOfWork.Repository<Customer>().Entities
                .Include(x => x.Village)
                .Join(request.VillagesIds,
                c => c.VillageId,
                v => v,
                (c, v) => new { c })
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.ProductInstallments)
            .ThenInclude(x => x.Product)
            .Include(x => x.ProductInstallments)
            .ThenInclude(x => x.Installments)
            .Where(x => x.Balance > 0),
            x => x.c.Id,
            x => x.CustomerId,
            (c, i) => new { c, i })
            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.ProductInstallments)
            .ThenInclude(x => x.Installments)
            .Where(x => x.OrderDate < orderDate)
            .Select(x => new { x.OrderDate, x.CustomerId }),
            x => x.i.CustomerId,
            x => x.CustomerId,
            (cust, ord) => new { cust, ord })
            .Select(x => new PrintVillagesCustomersDto()
            {
                CustomerId = x.cust.c.c.Id,
                CustomerName = x.cust.c.c.Name,
                Address = !string.IsNullOrWhiteSpace(x.cust.c.c.Address1) ?
                string.IsNullOrWhiteSpace(x.cust.c.c.Address2) ?
                $"{x.cust.c.c.Address1}//{x.cust.c.c.Address2}" : $"{x.cust.c.c.Address1}" : $"{x.cust.c.c.Address2}",

                City = x.cust.c.c.Village!.ArabicName,
                Phone = !string.IsNullOrWhiteSpace(x.cust.c.c.Phone1) ?
                        !string.IsNullOrWhiteSpace(x.cust.c.c.Phone2) ?
                        $"{x.cust.c.c.Phone1},{x.cust.c.c.Phone2}" :
                            $"{x.cust.c.c.Phone1}"
                        : "",
                Notes = $"{x.cust.c.c.Notes}",
                InstallmentValue = x.cust.i.InstalmentValue,
                Remain = x.cust.i.Balance,
                LastPayed = x.cust.i.ProductInstallments != null && x.cust.i.ProductInstallments.Any() ? x.cust.i.ProductInstallments.Max(d => d.PayedOn) : x.ord.OrderDate,
                ProductName = x.cust.i.ProductInstallments.Select(p => p.Product.Name).FirstOrDefault(),
                Count = x.cust.i.ProductInstallments.Select(i => i.Installments).Count()
            }).ToList();
        return await Result<List<PrintVillagesCustomersDto>>.SuccessAsync([.. result.OrderBy(x => x.LastPayed)]);

    }
}
