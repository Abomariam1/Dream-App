using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record CustomerReceiptQuery(List<int> VillagesIds) : IRequest<Result<List<PrintVillagesCustomersDto>>>;

internal class CustomerReceiptQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<CustomerReceiptQuery, Result<List<PrintVillagesCustomersDto>>>
{
    public Task<Result<List<PrintVillagesCustomersDto>>> Handle(CustomerReceiptQuery request, CancellationToken cancellationToken)
    {
        List<PrintVillagesCustomersDto> toPrint = [];

        foreach(var village in request.VillagesIds)
        {
            var customersWithInstallments = unitOfWork.Repository<CustomerInstallment>().Entities
               .Include(c => c.Customer)
               .Include(c => c.Installments)
               .Join(unitOfWork.Repository<Village>().Entities
               .Where(x => x.Id == village),
               x => x.Customer!.VillageId,
               v => v.Id,
               (inst, vil) => new { inst, vil })
               .Select(cust => new PrintVillagesCustomersDto
               {
                   CustomerId = cust.inst.Customer!.Id,
                   CustomerName = cust.inst.Customer.Name,
                   Address = $"{cust.inst.Customer.Address1}//{cust.inst.Customer.Address2}",
                   City = cust.vil.ArabicName,
                   Phone = $"{cust.inst.Customer.Phone1},{cust.inst.Customer.Phone2}",
                   InstallmentValue = cust.inst.InstalmentValue,
                   Remain = cust.inst.Balance,
                   LastPayed = (DateTime)(cust.inst.Installments!.Count > 0 ? cust.inst.Installments.Max(d => d.PayedOn) : cust.inst.CreatedDate)!,
               });
            toPrint.AddRange(customersWithInstallments);
        }

        return Task.FromResult(Result<List<PrintVillagesCustomersDto>>.Success(toPrint));
    }


}
