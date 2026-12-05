using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record CustomerReceiptQuery(List<Guid> VillagesIds) : IRequest<Result<List<PrintVillagesCustomersDto>>>;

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
               .Include(c => c.ProductInstallments)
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
                   LastPayed = (DateTime)(cust.inst.ProductInstallments!.Count > 0 ? cust.inst.ProductInstallments.Max(d => d.PayedOn) : cust.inst.CreatedDate)!,
               });
            toPrint.AddRange(customersWithInstallments);
        }

        return Task.FromResult(Result<List<PrintVillagesCustomersDto>>.Success(toPrint));
    }


}
